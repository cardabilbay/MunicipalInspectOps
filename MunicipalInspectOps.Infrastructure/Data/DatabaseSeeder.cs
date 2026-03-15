namespace MunicipalInspectOps.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Enums;
using MunicipalInspectOps.Core.Models;

public class DatabaseSeeder
{
    private readonly MunicipalInspectDbContext _context;

    public DatabaseSeeder(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        // Ensure database is created
        await _context.Database.EnsureCreatedAsync();

        // Seed in correct order with saves to ensure FK constraints are met
        
        // 1. Independent entities first
        await SeedRolesAsync();
        await _context.SaveChangesAsync();
        
        await SeedEstablishmentCategoriesAsync();
        await _context.SaveChangesAsync();
        
        await SeedDistrictsAsync();
        await _context.SaveChangesAsync();
        
        // 2. Users (depends on Roles)
        await SeedUsersAsync();
        await _context.SaveChangesAsync();
        
        // 3. Establishments (depends on Districts and Categories)
        await SeedEstablishmentsAsync();
        await _context.SaveChangesAsync();
        
        // 4. Inspector Teams (depends on Districts and Users)
        await SeedInspectorTeamsAsync();
        await _context.SaveChangesAsync();
        
        // 5. Assign users to teams (depends on Teams)
        await SeedUserTeamAssignmentsAsync();
        
        // 6. Inspection Cases (depends on all above)
        await SeedInspectionCasesAsync();
        
        // 7. Violations and Follow-ups (depends on Cases)
        await SeedViolationsAndFollowUpsAsync();
        await _context.SaveChangesAsync();
    }

    private async Task SeedRolesAsync()
    {
        if (!await _context.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new() { Name = "Administrator", Description = "Full system access", IsActive = true },
                new() { Name = "Inspector", Description = "Field inspection staff", IsActive = true },
                new() { Name = "Supervisor", Description = "Team supervisor with approval rights", IsActive = true },
                new() { Name = "Viewer", Description = "Read-only access", IsActive = true }
            };

            _context.Roles.AddRange(roles);
        }
    }

    private async Task SeedEstablishmentCategoriesAsync()
    {
        if (!await _context.EstablishmentCategories.AnyAsync())
        {
            var categories = new List<EstablishmentCategory>
            {
                new() { Name = "Public Market", Type = EstablishmentType.Market, Description = "Public markets and bazaars", DefaultInspectionIntervalDays = 14, IsActive = true },
                new() { Name = "Bakery", Type = EstablishmentType.Bakery, Description = "Bread and pastry shops", DefaultInspectionIntervalDays = 30, IsActive = true },
                new() { Name = "Cafe", Type = EstablishmentType.Cafe, Description = "Coffee shops and cafes", DefaultInspectionIntervalDays = 30, IsActive = true },
                new() { Name = "Restaurant", Type = EstablishmentType.Restaurant, Description = "Full-service restaurants", DefaultInspectionIntervalDays = 21, IsActive = true },
                new() { Name = "Street Vendor", Type = EstablishmentType.StreetVendor, Description = "Mobile and street food vendors", DefaultInspectionIntervalDays = 14, IsActive = true },
                new() { Name = "Food Truck", Type = EstablishmentType.FoodTruck, Description = "Mobile food trucks", DefaultInspectionIntervalDays = 21, IsActive = true },
                new() { Name = "Grocery Store", Type = EstablishmentType.GroceryStore, Description = "Food retail stores", DefaultInspectionIntervalDays = 30, IsActive = true },
                new() { Name = "Butcher Shop", Type = EstablishmentType.Butcher, Description = "Meat processing and sales", DefaultInspectionIntervalDays = 14, IsActive = true }
            };

            _context.EstablishmentCategories.AddRange(categories);
        }
    }

    private async Task SeedDistrictsAsync()
    {
        if (!await _context.Districts.AnyAsync())
        {
            var districts = new List<District>
            {
                new() { Name = "Central District", Code = "CTR", Description = "City center and main commercial area", IsActive = true },
                new() { Name = "North District", Code = "NRT", Description = "Northern residential and commercial zone", IsActive = true },
                new() { Name = "South District", Code = "STH", Description = "Southern industrial and residential area", IsActive = true },
                new() { Name = "East District", Code = "EST", Description = "Eastern commercial district", IsActive = true },
                new() { Name = "West District", Code = "WST", Description = "Western residential zone", IsActive = true }
            };

            _context.Districts.AddRange(districts);
        }
    }

    private async Task SeedUsersAsync()
    {
        if (!await _context.Users.AnyAsync())
        {
            var passwordHash = HashPassword("Password123!");
            
            var users = new List<AppUser>
            {
                new()
                {
                    Username = "admin",
                    PasswordHash = passwordHash,
                    FirstName = "System",
                    LastName = "Administrator",
                    Email = "admin@municipality.gov",
                    RoleId = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "inspector1",
                    PasswordHash = passwordHash,
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@municipality.gov",
                    RoleId = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "inspector2",
                    PasswordHash = passwordHash,
                    FirstName = "Maria",
                    LastName = "Garcia",
                    Email = "maria.garcia@municipality.gov",
                    RoleId = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "supervisor1",
                    PasswordHash = passwordHash,
                    FirstName = "Robert",
                    LastName = "Johnson",
                    Email = "robert.johnson@municipality.gov",
                    RoleId = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "inspector3",
                    PasswordHash = passwordHash,
                    FirstName = "Ahmed",
                    LastName = "Hassan",
                    Email = "ahmed.hassan@municipality.gov",
                    RoleId = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Username = "inspector4",
                    PasswordHash = passwordHash,
                    FirstName = "Sarah",
                    LastName = "Williams",
                    Email = "sarah.williams@municipality.gov",
                    RoleId = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _context.Users.AddRange(users);
        }
    }

    private async Task SeedEstablishmentsAsync()
    {
        if (!await _context.Establishments.AnyAsync())
        {
            var establishments = new List<Establishment>
            {
                new()
                {
                    Name = "Central Market",
                    Address = "123 Main Street, Central District",
                    DistrictId = 1,
                    CategoryId = 1,
                    OwnerName = "Market Association",
                    OwnerPhone = "555-0100",
                    LicenseNumber = "MKT-2024-001",
                    LicenseExpiryDate = DateTime.UtcNow.AddYears(1),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Name = "Golden Bakery",
                    Address = "45 Oak Avenue, Central District",
                    DistrictId = 1,
                    CategoryId = 2,
                    OwnerName = "Ali Yilmaz",
                    OwnerPhone = "555-0101",
                    LicenseNumber = "BAK-2024-001",
                    LicenseExpiryDate = DateTime.UtcNow.AddYears(1),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Name = "Sunrise Cafe",
                    Address = "78 Park Road, North District",
                    DistrictId = 2,
                    CategoryId = 3,
                    OwnerName = "Emily Chen",
                    OwnerPhone = "555-0102",
                    LicenseNumber = "CAF-2024-001",
                    LicenseExpiryDate = DateTime.UtcNow.AddMonths(6),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Name = "Taste of Italy Restaurant",
                    Address = "200 River Street, South District",
                    DistrictId = 3,
                    CategoryId = 4,
                    OwnerName = "Marco Rossi",
                    OwnerPhone = "555-0103",
                    LicenseNumber = "RES-2024-001",
                    LicenseExpiryDate = DateTime.UtcNow.AddYears(1),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Name = "Street Food Corner",
                    Address = "Corner of 5th and Main, East District",
                    DistrictId = 4,
                    CategoryId = 5,
                    OwnerName = "Fatima Khan",
                    OwnerPhone = "555-0104",
                    LicenseNumber = "VND-2024-001",
                    LicenseExpiryDate = DateTime.UtcNow.AddMonths(6),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Name = "Fresh Mart Grocery",
                    Address = "300 Commerce Blvd, West District",
                    DistrictId = 5,
                    CategoryId = 7,
                    OwnerName = "David Park",
                    OwnerPhone = "555-0105",
                    LicenseNumber = "GRY-2024-001",
                    LicenseExpiryDate = DateTime.UtcNow.AddYears(1),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _context.Establishments.AddRange(establishments);
        }
    }

    private async Task SeedInspectorTeamsAsync()
    {
        if (!await _context.InspectorTeams.AnyAsync())
        {
            var teams = new List<InspectorTeam>
            {
                new()
                {
                    Name = "Central Inspection Team",
                    Code = "CIT-01",
                    DistrictId = 1,
                    TeamLeaderId = 4, // supervisor1
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Name = "North District Team",
                    Code = "NDT-01",
                    DistrictId = 2,
                    TeamLeaderId = 4, // supervisor1
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _context.InspectorTeams.AddRange(teams);
        }
    }

    private async Task SeedInspectionCasesAsync()
    {
        if (!await _context.InspectionCases.AnyAsync())
        {
            var cases = new List<InspectionCase>
            {
                new()
                {
                    CaseNumber = "INS-2024-00001",
                    EstablishmentId = 1,
                    Source = InspectionSource.Routine,
                    Priority = InspectionPriority.Normal,
                    Status = InspectionStatus.Pending,
                    Description = "Quarterly routine inspection of Central Market",
                    CreatedByUserId = 1,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new()
                {
                    CaseNumber = "INS-2024-00002",
                    EstablishmentId = 3,
                    Source = InspectionSource.Complaint,
                    Priority = InspectionPriority.High,
                    Status = InspectionStatus.Assigned,
                    Description = "Customer complaint regarding food handling practices",
                    AssignedTeamId = 1,
                    AssignedAt = DateTime.UtcNow.AddDays(-2),
                    CreatedByUserId = 1,
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                },
                new()
                {
                    CaseNumber = "INS-2024-00003",
                    EstablishmentId = 5,
                    Source = InspectionSource.Routine,
                    Priority = InspectionPriority.Normal,
                    Status = InspectionStatus.Pending,
                    Description = "Bi-weekly street vendor inspection",
                    CreatedByUserId = 4,
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new()
                {
                    CaseNumber = "INS-2024-00004",
                    EstablishmentId = 2,
                    Source = InspectionSource.Routine,
                    Priority = InspectionPriority.Normal,
                    Status = InspectionStatus.InProgress,
                    Description = "Monthly bakery inspection - checking hygiene standards",
                    AssignedTeamId = 1,
                    AssignedAt = DateTime.UtcNow.AddDays(-4),
                    CreatedByUserId = 4,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                }
            };

            _context.InspectionCases.AddRange(cases);
            await _context.SaveChangesAsync();

            // Add status history for the cases
            var statusHistories = new List<StatusHistory>
            {
                new()
                {
                    InspectionCaseId = 1,
                    PreviousStatus = InspectionStatus.Pending,
                    NewStatus = InspectionStatus.Pending,
                    ChangedByUserId = 1,
                    ChangedAt = DateTime.UtcNow.AddDays(-5),
                    Reason = "Case created"
                },
                new()
                {
                    InspectionCaseId = 2,
                    PreviousStatus = InspectionStatus.Pending,
                    NewStatus = InspectionStatus.Pending,
                    ChangedByUserId = 1,
                    ChangedAt = DateTime.UtcNow.AddDays(-3),
                    Reason = "Case created from complaint"
                },
                new()
                {
                    InspectionCaseId = 2,
                    PreviousStatus = InspectionStatus.Pending,
                    NewStatus = InspectionStatus.Assigned,
                    ChangedByUserId = 1,
                    ChangedAt = DateTime.UtcNow.AddDays(-2),
                    Reason = "Assigned to Central Inspection Team"
                },
                new()
                {
                    InspectionCaseId = 3,
                    PreviousStatus = InspectionStatus.Pending,
                    NewStatus = InspectionStatus.Pending,
                    ChangedByUserId = 4,
                    ChangedAt = DateTime.UtcNow.AddDays(-1),
                    Reason = "Case created"
                },
                new()
                {
                    InspectionCaseId = 4,
                    PreviousStatus = InspectionStatus.Pending,
                    NewStatus = InspectionStatus.Pending,
                    ChangedByUserId = 4,
                    ChangedAt = DateTime.UtcNow.AddDays(-5),
                    Reason = "Case created"
                },
                new()
                {
                    InspectionCaseId = 4,
                    PreviousStatus = InspectionStatus.Pending,
                    NewStatus = InspectionStatus.Assigned,
                    ChangedByUserId = 4,
                    ChangedAt = DateTime.UtcNow.AddDays(-4),
                    Reason = "Assigned to Central Inspection Team"
                },
                new()
                {
                    InspectionCaseId = 4,
                    PreviousStatus = InspectionStatus.Assigned,
                    NewStatus = InspectionStatus.InProgress,
                    ChangedByUserId = 2,
                    ChangedAt = DateTime.UtcNow.AddDays(-3),
                    Reason = "Inspector started work"
                }
            };

            _context.StatusHistories.AddRange(statusHistories);
        }
    }

    private async Task SeedViolationsAndFollowUpsAsync()
    {
        if (!await _context.ViolationRecords.AnyAsync())
        {
            // Add a high severity violation that will have a follow-up
            var violations = new List<ViolationRecord>
            {
                new()
                {
                    InspectionCaseId = 4,
                    ViolationCode = "HYG-001",
                    Description = "Improper food storage temperature - refrigerator at 12°C instead of required 5°C",
                    Severity = ViolationSeverity.Serious,
                    Location = "Main storage area",
                    CorrectiveAction = "Adjust refrigerator temperature and monitor for 24 hours",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    IsResolved = false
                },
                new()
                {
                    InspectionCaseId = 4,
                    ViolationCode = "SAN-003",
                    Description = "Minor cleanliness issue in preparation area",
                    Severity = ViolationSeverity.Minor,
                    Location = "Food prep station",
                    CorrectiveAction = "Clean and sanitize area",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    IsResolved = true,
                    ResolvedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            _context.ViolationRecords.AddRange(violations);
            await _context.SaveChangesAsync();

            // Add follow-ups
            var followUps = new List<FollowUpAction>
            {
                // 1. Pending follow-up from serious violation
                new()
                {
                    InspectionCaseId = 4,
                    ViolationRecordId = 1,
                    Action = "Follow-up inspection for temperature violation",
                    Description = "Verify refrigerator temperature has been corrected and proper food safety procedures are followed",
                    Status = FollowUpStatus.Pending,
                    DueDate = DateTime.UtcNow.AddDays(5),
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                },
                // 2. Completed follow-up ready for re-inspection
                new()
                {
                    InspectionCaseId = 2,
                    Action = "Verify hygiene certification",
                    Description = "Check if the establishment has obtained the missing hygiene certificate",
                    Status = FollowUpStatus.Completed,
                    DueDate = DateTime.UtcNow.AddDays(-1),
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    CompletedAt = DateTime.UtcNow.AddDays(-1),
                    CompletionNotes = "Certification verified via online portal. Physical inspection needed to confirm display."
                },
                // 3. Manually created follow-up
                new()
                {
                    InspectionCaseId = 1,
                    Action = "Manual spot check",
                    Description = "Supervisor requested a manual follow-up to check on previous minor issues",
                    Status = FollowUpStatus.Pending,
                    DueDate = DateTime.UtcNow.AddDays(3),
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            _context.FollowUpActions.AddRange(followUps);
        }
    }

    private async Task SeedUserTeamAssignmentsAsync()
    {
        // Assign inspectors to teams after teams are created
        var inspector1 = await _context.Users.FirstOrDefaultAsync(u => u.Username == "inspector1");
        var inspector2 = await _context.Users.FirstOrDefaultAsync(u => u.Username == "inspector2");
        var inspector3 = await _context.Users.FirstOrDefaultAsync(u => u.Username == "inspector3");
        var inspector4 = await _context.Users.FirstOrDefaultAsync(u => u.Username == "inspector4");

        if (inspector1 != null && inspector1.InspectorTeamId == null)
        {
            inspector1.InspectorTeamId = 1; // Central Inspection Team
        }
        if (inspector2 != null && inspector2.InspectorTeamId == null)
        {
            inspector2.InspectorTeamId = 1; // Central Inspection Team
        }
        if (inspector3 != null && inspector3.InspectorTeamId == null)
        {
            inspector3.InspectorTeamId = 2; // North District Team
        }
        if (inspector4 != null && inspector4.InspectorTeamId == null)
        {
            inspector4.InspectorTeamId = 2; // North District Team
        }

        await _context.SaveChangesAsync();
    }

    private static string HashPassword(string password)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
