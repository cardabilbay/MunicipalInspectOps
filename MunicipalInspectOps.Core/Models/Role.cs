namespace MunicipalInspectOps.Core.Models;

/// <summary>
/// Represents a user role in the system.
/// </summary>
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public ICollection<AppUser> Users { get; set; } = new List<AppUser>();
}
