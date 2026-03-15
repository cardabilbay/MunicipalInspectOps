namespace MunicipalInspectOps.Core.Models;

/// <summary>
/// Represents a team of inspectors.
/// </summary>
public class InspectorTeam
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public int TeamLeaderId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public District District { get; set; } = null!;
    public AppUser TeamLeader { get; set; } = null!;
    public ICollection<AppUser> Members { get; set; } = new List<AppUser>();
    public ICollection<InspectionCase> AssignedCases { get; set; } = new List<InspectionCase>();
}
