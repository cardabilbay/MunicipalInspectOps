namespace MunicipalInspectOps.Core.Models;

using MunicipalInspectOps.Core.Enums;

/// <summary>
/// Represents a violation found during an inspection.
/// </summary>
public class ViolationRecord
{
    public int Id { get; set; }
    public int InspectionCaseId { get; set; }
    public int? InspectionVisitId { get; set; }
    public string ViolationCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ViolationSeverity Severity { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? CorrectiveAction { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
    public bool IsResolved { get; set; } = false;
    
    // Navigation properties
    public InspectionCase InspectionCase { get; set; } = null!;
    public InspectionVisit? InspectionVisit { get; set; }
    public ICollection<FollowUpAction> FollowUpActions { get; set; } = new List<FollowUpAction>();
}
