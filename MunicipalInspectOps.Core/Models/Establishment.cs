namespace MunicipalInspectOps.Core.Models;

using MunicipalInspectOps.Core.Enums;

/// <summary>
/// Represents an establishment that can be inspected.
/// </summary>
public class Establishment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public int CategoryId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerPhone { get; set; } = string.Empty;
    public string LicenseNumber { get; set; } = string.Empty;
    public DateTime LicenseExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastInspectionDate { get; set; }
    
    // Navigation properties
    public District District { get; set; } = null!;
    public EstablishmentCategory Category { get; set; } = null!;
    public ICollection<InspectionCase> InspectionCases { get; set; } = new List<InspectionCase>();
}
