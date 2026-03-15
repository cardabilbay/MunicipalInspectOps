namespace MunicipalInspectOps.Core.Models;

/// <summary>
/// Represents a visit made during an inspection.
/// </summary>
public class InspectionVisit
{
    public int Id { get; set; }
    public int InspectionCaseId { get; set; }
    public DateTime VisitDate { get; set; }
    public int PerformedByUserId { get; set; }
    public string Findings { get; set; } = string.Empty;
    public string? Recommendations { get; set; }
    public bool EstablishmentWasOpen { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public InspectionCase InspectionCase { get; set; } = null!;
    public AppUser PerformedBy { get; set; } = null!;
}
