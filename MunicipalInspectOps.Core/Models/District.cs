namespace MunicipalInspectOps.Core.Models;

/// <summary>
/// Represents a geographical district for inspection coverage.
/// </summary>
public class District
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Establishment> Establishments { get; set; } = new List<Establishment>();
    public ICollection<InspectorTeam> InspectorTeams { get; set; } = new List<InspectorTeam>();
}
