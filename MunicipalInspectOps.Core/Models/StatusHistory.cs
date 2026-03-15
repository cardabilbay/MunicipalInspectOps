namespace MunicipalInspectOps.Core.Models;

using MunicipalInspectOps.Core.Enums;

/// <summary>
/// Represents the history of status changes for an inspection case.
/// </summary>
public class StatusHistory
{
    public int Id { get; set; }
    public int InspectionCaseId { get; set; }
    public InspectionStatus PreviousStatus { get; set; }
    public InspectionStatus NewStatus { get; set; }
    public int ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
    
    // Navigation properties
    public InspectionCase InspectionCase { get; set; } = null!;
    public AppUser ChangedBy { get; set; } = null!;
}
