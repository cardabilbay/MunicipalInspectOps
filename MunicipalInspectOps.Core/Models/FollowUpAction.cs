namespace MunicipalInspectOps.Core.Models;

using MunicipalInspectOps.Core.Enums;

/// <summary>
/// Represents a follow-up action required for a violation or case.
/// </summary>
public class FollowUpAction
{
    public int Id { get; set; }
    public int InspectionCaseId { get; set; }
    public int? ViolationRecordId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public FollowUpStatus Status { get; set; } = FollowUpStatus.Pending;
    public DateTime DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? CompletionNotes { get; set; }
    
    public int? ReInspectionCaseId { get; set; }
    
    // Navigation properties
    public InspectionCase InspectionCase { get; set; } = null!;
    public ViolationRecord? ViolationRecord { get; set; }
    public InspectionCase? ReInspectionCase { get; set; }
}
