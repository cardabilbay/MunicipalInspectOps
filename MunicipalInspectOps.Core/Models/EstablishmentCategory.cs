namespace MunicipalInspectOps.Core.Models;

using MunicipalInspectOps.Core.Enums;

/// <summary>
/// Represents a category of establishment for classification.
/// </summary>
public class EstablishmentCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public EstablishmentType Type { get; set; }
    public string Description { get; set; } = string.Empty;
    public int DefaultInspectionIntervalDays { get; set; } = 30;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public ICollection<Establishment> Establishments { get; set; } = new List<Establishment>();
}
