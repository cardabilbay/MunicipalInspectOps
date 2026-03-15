namespace MunicipalInspectOps.Infrastructure.Services;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Enums;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;
using MunicipalInspectOps.Infrastructure.Repositories;

public class InspectionService
{
    private readonly InspectionCaseRepository _caseRepository;
    private readonly StatusHistoryRepository _statusHistoryRepository;
    private readonly ViolationRepository _violationRepository;
    private readonly InspectorTeamRepository _teamRepository;
    private readonly MunicipalInspectDbContext _context;

    public InspectionService(
        InspectionCaseRepository caseRepository,
        StatusHistoryRepository statusHistoryRepository,
        ViolationRepository violationRepository,
        InspectorTeamRepository teamRepository,
        MunicipalInspectDbContext context)
    {
        _caseRepository = caseRepository;
        _statusHistoryRepository = statusHistoryRepository;
        _violationRepository = violationRepository;
        _teamRepository = teamRepository;
        _context = context;
    }

    #region Case Creation

    public async Task<InspectionCase> CreateCaseAsync(
        int establishmentId,
        InspectionSource source,
        InspectionPriority priority,
        string description,
        int createdByUserId)
    {
        var caseNumber = await _caseRepository.GenerateCaseNumberAsync();
        
        var inspectionCase = new InspectionCase
        {
            CaseNumber = caseNumber,
            EstablishmentId = establishmentId,
            Source = source,
            Priority = priority,
            Status = InspectionStatus.Pending,
            Description = description,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow
        };

        var createdCase = await _caseRepository.AddAsync(inspectionCase);
        await CreateStatusHistoryAsync(createdCase.Id, InspectionStatus.Pending, InspectionStatus.Pending, createdByUserId, "Case created");

        return createdCase;
    }

    #endregion

    #region Case Assignment (Supervisor)

    public async Task<(bool Success, string Message)> AssignToTeamAsync(int caseId, int teamId, int changedByUserId)
    {
        var inspectionCase = await _caseRepository.GetByIdAsync(caseId);
        if (inspectionCase == null)
            return (false, "Case not found.");

        var team = await _teamRepository.GetByIdAsync(teamId);
        if (team == null)
            return (false, "Team not found.");

        var previousStatus = inspectionCase.Status;
        
        inspectionCase.AssignedTeamId = teamId;
        inspectionCase.AssignedAt = DateTime.UtcNow;
        inspectionCase.Status = InspectionStatus.Assigned;

        await _caseRepository.UpdateAsync(inspectionCase);
        await CreateStatusHistoryAsync(caseId, previousStatus, InspectionStatus.Assigned, changedByUserId, $"Assigned to {team.Name}");

        return (true, $"Case assigned to {team.Name} successfully.");
    }

    #endregion

    #region Status Updates with Business Rules

    public async Task<(bool Success, string Message)> UpdateStatusAsync(int caseId, InspectionStatus newStatus, int changedByUserId, string? reason = null)
    {
        var inspectionCase = await _caseRepository.GetByIdAsync(caseId);
        if (inspectionCase == null)
            return (false, "Case not found.");

        var previousStatus = inspectionCase.Status;

        var validationResult = ValidateStatusTransition(inspectionCase, newStatus);
        if (!validationResult.IsValid)
            return (false, validationResult.Message);

        inspectionCase.Status = newStatus;
        
        if (newStatus == InspectionStatus.Completed)
        {
            inspectionCase.CompletedAt = DateTime.UtcNow;
        }
        else if (newStatus == InspectionStatus.Closed)
        {
            inspectionCase.CompletedAt ??= DateTime.UtcNow;
        }

        await _caseRepository.UpdateAsync(inspectionCase);
        await CreateStatusHistoryAsync(caseId, previousStatus, newStatus, changedByUserId, reason);

        return (true, $"Status updated to {newStatus}.");
    }

    private (bool IsValid, string Message) ValidateStatusTransition(InspectionCase inspectionCase, InspectionStatus newStatus)
    {
        var currentStatus = inspectionCase.Status;

        var validTransitions = GetValidNextStatuses(currentStatus, inspectionCase.AssignedTeamId.HasValue);
        if (!validTransitions.Contains(newStatus))
        {
            return (false, $"Cannot change status from {currentStatus} to {newStatus}.");
        }

        switch (newStatus)
        {
            case InspectionStatus.InProgress:
                if (!inspectionCase.AssignedTeamId.HasValue)
                    return (false, "Case must be assigned to a team before starting work.");
                break;

            case InspectionStatus.Completed:
                if (!inspectionCase.AssignedTeamId.HasValue)
                    return (false, "Case must be assigned to a team before completion.");
                break;

            case InspectionStatus.Closed:
                var hasOpenFollowUps = _context.FollowUpActions.Any(f => f.InspectionCaseId == inspectionCase.Id && f.Status != FollowUpStatus.Completed && f.Status != FollowUpStatus.Cancelled);
                if (hasOpenFollowUps)
                    return (false, "Cannot close case with pending follow-up actions.");
                break;
        }

        return (true, string.Empty);
    }

    public List<InspectionStatus> GetValidNextStatuses(InspectionStatus current, bool isAssigned)
    {
        return current switch
        {
            InspectionStatus.Pending => new List<InspectionStatus> { InspectionStatus.Assigned, InspectionStatus.Cancelled },
            InspectionStatus.Assigned => new List<InspectionStatus> { InspectionStatus.InProgress, InspectionStatus.Cancelled },
            InspectionStatus.InProgress => new List<InspectionStatus> { InspectionStatus.Completed },
            InspectionStatus.Completed => new List<InspectionStatus> { InspectionStatus.Closed },
            _ => new List<InspectionStatus>()
        };
    }

    #endregion

    #region Violation Recording with Auto Follow-Up

    public async Task<(bool Success, string Message, ViolationRecord? Violation)> RecordViolationAsync(
        int caseId,
        string violationCode,
        string description,
        ViolationSeverity severity,
        string location,
        int recordedByUserId,
        int? teamId = null,
        string? correctiveAction = null)
    {
        var inspectionCase = await _caseRepository.GetByIdAsync(caseId);
        if (inspectionCase == null)
            return (false, "Case not found.", null);

        if (teamId.HasValue && inspectionCase.AssignedTeamId != teamId)
            return (false, "You can only record violations for cases assigned to your team.", null);

        var violation = new ViolationRecord
        {
            InspectionCaseId = caseId,
            ViolationCode = violationCode,
            Description = description,
            Severity = severity,
            Location = location,
            CorrectiveAction = correctiveAction,
            CreatedAt = DateTime.UtcNow,
            IsResolved = false
        };

        var createdViolation = await _violationRepository.AddAsync(violation);

        // Auto-create follow-up action for Serious or Critical violations
        if (severity == ViolationSeverity.Serious || severity == ViolationSeverity.Critical)
        {
            await CreateFollowUpAsync(caseId, $"Follow-up for {severity} violation", $"Automatic follow-up for violation: {violationCode} - {description}", DateTime.UtcNow.AddDays(severity == ViolationSeverity.Critical ? 7 : 14), createdViolation.Id);
        }

        return (true, $"Violation recorded successfully.{(severity >= ViolationSeverity.Serious ? " Follow-up action auto-created." : "")}", createdViolation);
    }

    #endregion

    #region Follow-Up Management

    public async Task<FollowUpAction> CreateFollowUpAsync(int caseId, string action, string description, DateTime dueDate, int? violationRecordId = null)
    {
        var followUp = new FollowUpAction
        {
            InspectionCaseId = caseId,
            ViolationRecordId = violationRecordId,
            Action = action,
            Description = description,
            Status = FollowUpStatus.Pending,
            DueDate = dueDate,
            CreatedAt = DateTime.UtcNow
        };
        _context.FollowUpActions.Add(followUp);
        await _context.SaveChangesAsync();
        return followUp;
    }

    public async Task<IEnumerable<FollowUpAction>> GetPendingFollowUpsAsync()
    {
        return await _context.FollowUpActions
            .Include(f => f.InspectionCase)
                .ThenInclude(c => c!.Establishment)
            .Include(f => f.ViolationRecord)
            .Where(f => f.Status != FollowUpStatus.Completed && f.Status != FollowUpStatus.Cancelled)
            .OrderBy(f => f.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<FollowUpAction>> GetCompletedFollowUpsAsync()
    {
        return await _context.FollowUpActions
            .Include(f => f.InspectionCase)
                .ThenInclude(c => c!.Establishment)
            .Include(f => f.ViolationRecord)
            .Include(f => f.ReInspectionCase)
            .Where(f => f.Status == FollowUpStatus.Completed)
            .OrderByDescending(f => f.CompletedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<FollowUpAction>> GetCaseFollowUpsAsync(int caseId)
    {
        return await _context.FollowUpActions
            .Include(f => f.ViolationRecord)
            .Where(f => f.InspectionCaseId == caseId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> CompleteFollowUpAsync(int followUpId, string completionNotes, int completedByUserId)
    {
        var followUp = await _context.FollowUpActions
            .Include(f => f.InspectionCase)
            .FirstOrDefaultAsync(f => f.Id == followUpId);
            
        if (followUp == null)
            return (false, "Follow-up action not found.");

        if (followUp.Status == FollowUpStatus.Completed)
            return (false, "Follow-up is already completed.");

        followUp.Status = FollowUpStatus.Completed;
        followUp.CompletedAt = DateTime.UtcNow;
        followUp.CompletionNotes = completionNotes;

        await _context.SaveChangesAsync();
        return (true, "Follow-up marked as completed.");
    }

    public async Task<(bool Success, string Message, InspectionCase? ReInspectionCase)> InitiateReInspectionAsync(int followUpId, int initiatedByUserId)
    {
        var followUp = await _context.FollowUpActions
            .Include(f => f.InspectionCase)
            .FirstOrDefaultAsync(f => f.Id == followUpId);

        if (followUp == null)
            return (false, "Follow-up action not found.", null);

        if (followUp.Status != FollowUpStatus.Completed)
            return (false, "Follow-up must be completed before initiating a re-inspection.", null);

        if (followUp.ReInspectionCaseId.HasValue)
            return (false, $"A re-inspection case ({followUp.ReInspectionCaseId}) has already been created for this follow-up.", null);

        var originalCase = followUp.InspectionCase;
        if (originalCase == null)
            return (false, "Original case not found.", null);

        var caseNumber = await _caseRepository.GenerateCaseNumberAsync();
        var reInspectionCase = new InspectionCase
        {
            CaseNumber = caseNumber,
            EstablishmentId = originalCase.EstablishmentId,
            Source = InspectionSource.FollowUp,
            Priority = originalCase.Priority,
            Status = InspectionStatus.Pending,
            Description = $"Re-inspection initiated from follow-up #{followUpId}. Original Case: {originalCase.CaseNumber}",
            CreatedByUserId = initiatedByUserId,
            CreatedAt = DateTime.UtcNow,
            Notes = $"Related to Case: {originalCase.CaseNumber}, Follow-Up: {followUpId}"
        };

        var createdCase = await _caseRepository.AddAsync(reInspectionCase);
        
        // Link re-inspection back to follow-up
        followUp.ReInspectionCaseId = createdCase.Id;
        await _context.SaveChangesAsync();

        await CreateStatusHistoryAsync(createdCase.Id, InspectionStatus.Pending, InspectionStatus.Pending, initiatedByUserId, $"Re-inspection initiated from follow-up #{followUpId} (Original Case: {originalCase.CaseNumber})");

        return (true, $"Re-inspection case {createdCase.CaseNumber} created successfully.", createdCase);
    }

    #endregion

    #region Role-Based Case Retrieval

    public async Task<IEnumerable<InspectionCase>> GetOpenCasesAsync()
    {
        return await _caseRepository.GetOpenCasesAsync();
    }

    public async Task<IEnumerable<InspectionCase>> GetCasesForInspectorAsync(int teamId)
    {
        return await _context.InspectionCases
            .Include(c => c.Establishment)
                .ThenInclude(e => e!.District)
            .Include(c => c.Establishment)
                .ThenInclude(e => e!.Category)
            .Include(c => c.AssignedTeam)
            .Where(c => c.AssignedTeamId == teamId && 
                   c.Status != InspectionStatus.Closed && 
                   c.Status != InspectionStatus.Cancelled)
            .OrderByDescending(c => c.Priority)
            .ThenBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<InspectionCase?> GetCaseDetailsAsync(int caseId)
    {
        return await _caseRepository.GetByIdAsync(caseId);
    }

    public async Task<bool> CanInspectorAccessCaseAsync(int caseId, int teamId)
    {
        var inspectionCase = await _context.InspectionCases.FindAsync(caseId);
        return inspectionCase?.AssignedTeamId == teamId;
    }

    #endregion

    #region Status History

    public async Task<IEnumerable<StatusHistory>> GetCaseStatusHistoryAsync(int caseId)
    {
        return await _statusHistoryRepository.GetByCaseIdAsync(caseId);
    }

    private async Task CreateStatusHistoryAsync(int caseId, InspectionStatus previousStatus, InspectionStatus newStatus, int changedByUserId, string? reason = null)
    {
        var statusHistory = new StatusHistory
        {
            InspectionCaseId = caseId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Reason = reason ?? $"Status changed from {previousStatus} to {newStatus}"
        };
        await _statusHistoryRepository.AddAsync(statusHistory);
    }

    #endregion

    #region Violation Management

    public async Task<IEnumerable<ViolationRecord>> GetCaseViolationsAsync(int caseId)
    {
        return await _violationRepository.GetByCaseIdAsync(caseId);
    }

    public async Task<bool> ResolveViolationAsync(int violationId, string? resolutionNotes = null)
    {
        var violation = await _violationRepository.GetByIdAsync(violationId);
        if (violation == null) return false;

        violation.IsResolved = true;
        violation.ResolvedAt = DateTime.UtcNow;
        
        if (!string.IsNullOrEmpty(resolutionNotes))
        {
            violation.CorrectiveAction = resolutionNotes;
        }

        await _violationRepository.UpdateAsync(violation);
        return true;
    }

    #endregion
}
