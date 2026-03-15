namespace MunicipalInspectOps.Core.Models;

using MunicipalInspectOps.Core.Enums;

/// <summary>
/// Represents an inspection case for an establishment.
/// </summary>
public class InspectionCase
{
    public int Id { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
    public int EstablishmentId { get; set; }
    public InspectionSource Source { get; set; }
    public InspectionPriority Priority { get; set; } = InspectionPriority.Normal;
    public InspectionStatus Status { get; set; } = InspectionStatus.Pending;
    public string Description { get; set; } = string.Empty;
    public int? AssignedTeamId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AssignedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public string? Notes { get; set; }
    
    // Navigation properties
    public Establishment Establishment { get; set; } = null!;
    public InspectorTeam? AssignedTeam { get; set; }
    public AppUser CreatedBy { get; set; } = null!;
    public ICollection<InspectionVisit> Visits { get; set; } = new List<InspectionVisit>();
    public ICollection<ViolationRecord> Violations { get; set; } = new List<ViolationRecord>();
    public ICollection<FollowUpAction> FollowUpActions { get; set; } = new List<FollowUpAction>();
    public ICollection<StatusHistory> StatusHistory { get; set; } = new List<StatusHistory>();
}
