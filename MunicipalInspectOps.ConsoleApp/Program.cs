using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MunicipalInspectOps.Core.Enums;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure;
using MunicipalInspectOps.Infrastructure.Repositories;
using MunicipalInspectOps.Infrastructure.Services;

// Build host with DI
var databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "municipal_inspect.db");
var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddInfrastructureServices(databasePath);
    })
    .Build();

// Initialize database with seed data
await host.Services.InitializeDatabaseAsync();

// Get required services
var authService = host.Services.GetRequiredService<AuthenticationService>();
var inspectionService = host.Services.GetRequiredService<InspectionService>();
var establishmentRepository = host.Services.GetRequiredService<EstablishmentRepository>();
var teamRepository = host.Services.GetRequiredService<InspectorTeamRepository>();

// Application state
AppUser? currentUser = null;

// Main application loop
while (true)
{
    Console.Clear();
    PrintHeader();
    
    if (currentUser == null)
    {
        await LoginScreen();
    }
    else
    {
        await ShowRoleBasedMenu();
    }
}

async Task LoginScreen()
{
    Console.WriteLine("                        USER LOGIN");
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    Console.WriteLine();
    Console.Write("Username: ");
    var username = Console.ReadLine() ?? string.Empty;
    
    Console.Write("Password: ");
    var password = ReadPassword();
    
    Console.WriteLine();
    
    currentUser = await authService.LoginAsync(username, password);
    
    if (currentUser != null)
    {
        Console.WriteLine($"\n✓ Welcome, {currentUser.FirstName} {currentUser.LastName} ({currentUser.Role.Name})");
        Console.WriteLine("  Press any key to continue...");
        Console.ReadKey();
    }
    else
    {
        Console.WriteLine("\n✗ Invalid username or password. Press any key to try again...");
        Console.ReadKey();
    }
}

async Task ShowRoleBasedMenu()
{
    var roleName = currentUser!.Role.Name;
    
    switch (roleName)
    {
        case "Administrator":
            await AdminMenu();
            break;
        case "Supervisor":
            await SupervisorMenu();
            break;
        case "Inspector":
            await InspectorMenu();
            break;
        default:
            await ViewerMenu();
            break;
    }
}

#region Admin Menu

async Task AdminMenu()
{
    PrintUserInfo("Administrator");
    Console.WriteLine("  1. Create Inspection Case");
    Console.WriteLine("  2. View Open Cases");
    Console.WriteLine("  3. Assign Case to Team");
    Console.WriteLine("  4. Update Case Status");
    Console.WriteLine("  5. View Case Status History");
    Console.WriteLine("  6. Create Manual Follow-Up");
    Console.WriteLine("  7. Manage Follow-Ups (Pending/Completed)");
    Console.WriteLine();
    Console.WriteLine("  0. Logout");
    Console.WriteLine();
    Console.Write("Select: ");
    
    var choice = Console.ReadLine();
    
    switch (choice)
    {
        case "1": await CreateInspectionCase(); break;
        case "2": await ListOpenCases(); break;
        case "3": await AssignCaseToTeam(); break;
        case "4": await UpdateGenericCaseStatus(); break;
        case "5": await ViewStatusHistory(); break;
        case "6": await CreateManualFollowUp(); break;
        case "7": await ManageFollowUpsFlow(); break;
        case "0": Logout(); break;
        default: ShowInvalidOption(); break;
    }
}

#endregion

#region Supervisor Menu

async Task SupervisorMenu()
{
    PrintUserInfo("Supervisor");
    Console.WriteLine("  1. View Open Cases");
    Console.WriteLine("  2. Assign Case to Team");
    Console.WriteLine("  3. Update Case Status");
    Console.WriteLine("  4. View Status History");
    Console.WriteLine("  5. Create Manual Follow-Up");
    Console.WriteLine("  6. Manage Follow-Ups (Pending/Completed)");
    Console.WriteLine();
    Console.WriteLine("  0. Logout");
    Console.WriteLine();
    Console.Write("Select: ");
    
    var choice = Console.ReadLine();
    
    switch (choice)
    {
        case "1": await ListOpenCases(); break;
        case "2": await AssignCaseToTeam(); break;
        case "3": await UpdateGenericCaseStatus(); break;
        case "4": await ViewStatusHistory(); break;
        case "5": await CreateManualFollowUp(); break;
        case "6": await ManageFollowUpsFlow(); break;
        case "0": Logout(); break;
        default: ShowInvalidOption(); break;
    }
}

#endregion

#region Inspector Menu

async Task InspectorMenu()
{
    // Get inspector's team
    var teamId = currentUser!.InspectorTeamId;
    if (teamId == null)
    {
        PrintUserInfo("Inspector");
        Console.WriteLine();
        Console.WriteLine("  ⚠ You are not assigned to any inspection team.");
        Console.WriteLine("  Please contact your supervisor.");
        Console.WriteLine();
        Console.WriteLine("  0. Logout");
        Console.WriteLine();
        Console.Write("Select: ");
        
        var choice = Console.ReadLine();
        if (choice == "0") Logout();
        return;
    }
    
    var team = await teamRepository.GetByIdAsync(teamId.Value);
    PrintUserInfo("Inspector", team?.Name);
    
    Console.WriteLine("  1. View My Team's Cases");
    Console.WriteLine("  2. Start Case (InProgress)");
    Console.WriteLine("  3. Complete Case");
    Console.WriteLine("  4. Record Violation");
    Console.WriteLine("  5. View Case Status History");
    Console.WriteLine();
    Console.WriteLine("  0. Logout");
    Console.WriteLine();
    Console.Write("Select: ");
    
    var choice2 = Console.ReadLine();
    
    switch (choice2)
    {
        case "1": await ViewMyTeamsCases(teamId.Value); break;
        case "2": await StartCase(teamId.Value); break;
        case "3": await CompleteCase(teamId.Value); break;
        case "4": await RecordViolation(teamId.Value); break;
        case "5": await ViewStatusHistory(); break;
        case "0": Logout(); break;
        default: ShowInvalidOption(); break;
    }
}

#endregion

#region Viewer Menu

async Task ViewerMenu()
{
    PrintUserInfo("Viewer");
    Console.WriteLine("  1. View Open Cases");
    Console.WriteLine();
    Console.WriteLine("  0. Logout");
    Console.WriteLine();
    Console.Write("Select: ");
    
    var choice = Console.ReadLine();
    
    switch (choice)
    {
        case "1": await ListOpenCases(); break;
        case "0": Logout(); break;
        default: ShowInvalidOption(); break;
    }
}

#endregion

#region Common Operations

async Task ListOpenCases()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    OPEN INSPECTION CASES");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetOpenCasesAsync()).ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No open inspection cases found.");
    }
    else
    {
        foreach (var c in cases)
        {
            var teamName = c.AssignedTeam?.Name ?? "Unassigned";
            var estName = c.Establishment?.Name ?? "N/A";
            Console.WriteLine($"[{c.Id}] {c.CaseNumber} | {estName}");
            Console.WriteLine($"    Priority: {c.Priority} | Status: {c.Status} | Team: {teamName}");
            Console.WriteLine($"    {Truncate(c.Description, 55)}");
            Console.WriteLine();
        }
    }
    
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    PressAnyKey();
}

async Task ViewStatusHistory()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    CASE STATUS HISTORY");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    Console.Write("Enter Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    var caseDetails = await inspectionService.GetCaseDetailsAsync(caseId);
    if (caseDetails == null)
    {
        Console.WriteLine("Case not found.");
        PressAnyKey();
        return;
    }
    
    var history = (await inspectionService.GetCaseStatusHistoryAsync(caseId)).ToList();
    
    Console.WriteLine();
    Console.WriteLine($"Case: {caseDetails.CaseNumber} - {caseDetails.Establishment?.Name ?? "N/A"}");
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    
    foreach (var h in history)
    {
        var changedBy = h.ChangedBy != null ? $"{h.ChangedBy.FirstName} {h.ChangedBy.LastName}" : "System";
        Console.WriteLine($"[{h.ChangedAt:yyyy-MM-dd HH:mm}] {h.PreviousStatus} → {h.NewStatus}");
        Console.WriteLine($"    By: {changedBy}");
        if (!string.IsNullOrEmpty(h.Reason))
            Console.WriteLine($"    Note: {h.Reason}");
        Console.WriteLine();
    }
    
    PressAnyKey();
}

async Task ViewPendingFollowUps()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    PENDING FOLLOW-UPS");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var followUps = (await inspectionService.GetPendingFollowUpsAsync()).ToList();
    
    if (!followUps.Any())
    {
        Console.WriteLine("No pending follow-up actions.");
    }
    else
    {
        foreach (var f in followUps)
        {
            var caseNum = f.InspectionCase?.CaseNumber ?? "N/A";
            var estName = f.InspectionCase?.Establishment?.Name ?? "N/A";
            var overdue = f.DueDate < DateTime.UtcNow ? " [OVERDUE]" : "";
            
            Console.WriteLine($"[{f.Id}] Case: {caseNum} - {estName}{overdue}");
            Console.WriteLine($"    Action: {f.Action}");
            Console.WriteLine($"    Due: {f.DueDate:yyyy-MM-dd} | Status: {f.Status}");
            Console.WriteLine();
        }
    }
    
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    PressAnyKey();
}

#endregion

#region Admin Operations

async Task CreateInspectionCase()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    CREATE INSPECTION CASE");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var establishments = (await establishmentRepository.GetAllAsync()).ToList();
    if (!establishments.Any())
    {
        Console.WriteLine("No establishments found.");
        PressAnyKey();
        return;
    }
    
    Console.WriteLine("Establishments:");
    foreach (var est in establishments.Take(10))
        Console.WriteLine($"  [{est.Id}] {est.Name} ({est.Category.Name})");
    Console.WriteLine();
    
    Console.Write("Establishment ID: ");
    if (!int.TryParse(Console.ReadLine(), out var estId) || !establishments.Any(e => e.Id == estId))
    {
        Console.WriteLine("Invalid establishment ID.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Source (1-Routine, 2-Complaint, 3-Referral): ");
    if (!int.TryParse(Console.ReadLine(), out var srcVal) || !Enum.IsDefined(typeof(InspectionSource), srcVal))
    {
        Console.WriteLine("Invalid source.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Priority (1-Low, 2-Normal, 3-High, 4-Urgent): ");
    if (!int.TryParse(Console.ReadLine(), out var priVal) || !Enum.IsDefined(typeof(InspectionPriority), priVal))
    {
        Console.WriteLine("Invalid priority.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Description: ");
    var description = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("Description is required.");
        PressAnyKey();
        return;
    }
    
    try
    {
        var newCase = await inspectionService.CreateCaseAsync(
            estId, (InspectionSource)srcVal, (InspectionPriority)priVal, description, currentUser!.Id);
        
        Console.WriteLine();
        Console.WriteLine($"✓ Case created: {newCase.CaseNumber}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Error: {ex.Message}");
    }
    
    PressAnyKey();
}

#endregion

#region Supervisor Operations

async Task AssignCaseToTeam()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    ASSIGN CASE TO TEAM");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetOpenCasesAsync())
        .Where(c => c.Status == InspectionStatus.Pending || c.Status == InspectionStatus.Assigned)
        .ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No cases available for assignment.");
        PressAnyKey();
        return;
    }
    
    foreach (var c in cases)
        Console.WriteLine($"[{c.Id}] {c.CaseNumber} - {c.Establishment?.Name ?? "N/A"} ({c.Status})");
    Console.WriteLine();
    
    Console.Write("Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    var teams = (await teamRepository.GetAllAsync()).ToList();
    if (!teams.Any())
    {
        Console.WriteLine("No teams available.");
        PressAnyKey();
        return;
    }
    
    Console.WriteLine();
    foreach (var t in teams)
        Console.WriteLine($"[{t.Id}] {t.Name} - {t.District.Name}");
    Console.WriteLine();
    
    Console.Write("Team ID: ");
    if (!int.TryParse(Console.ReadLine(), out var teamId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    var (success, message) = await inspectionService.AssignToTeamAsync(caseId, teamId, currentUser!.Id);
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

async Task UpdateGenericCaseStatus()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    UPDATE CASE STATUS");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetOpenCasesAsync()).ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No open cases found.");
        PressAnyKey();
        return;
    }
    
    foreach (var c in cases)
        Console.WriteLine($"[{c.Id}] {c.CaseNumber} - {c.Establishment?.Name ?? "N/A"} (Status: {c.Status})");
    Console.WriteLine();
    
    Console.Write("Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    var selectedCase = cases.FirstOrDefault(c => c.Id == caseId);
    if (selectedCase == null)
    {
        Console.WriteLine("Case not found.");
        PressAnyKey();
        return;
    }
    
    Console.WriteLine();
    Console.WriteLine($"Current Status: {selectedCase.Status}");
    Console.WriteLine();
    
    var validStatuses = inspectionService.GetValidNextStatuses(selectedCase.Status, selectedCase.AssignedTeamId.HasValue);
    if (!validStatuses.Any())
    {
        Console.WriteLine("No valid status transitions available for this case.");
        PressAnyKey();
        return;
    }
    
    Console.WriteLine("Available Status Transitions:");
    foreach (var status in validStatuses)
        Console.WriteLine($"  [{(int)status}] {status}");
    Console.WriteLine();
    
    Console.Write("Select New Status: ");
    if (!int.TryParse(Console.ReadLine(), out var statusValue) || !validStatuses.Contains((InspectionStatus)statusValue))
    {
        Console.WriteLine("Invalid status selection.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Enter Reason (optional): ");
    var reason = Console.ReadLine();
    
    var (success, message) = await inspectionService.UpdateStatusAsync(caseId, (InspectionStatus)statusValue, currentUser!.Id, reason);
    
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

async Task CreateManualFollowUp()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    CREATE MANUAL FOLLOW-UP");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetOpenCasesAsync()).ToList();
    if (!cases.Any())
    {
        Console.WriteLine("No open inspection cases found.");
        PressAnyKey();
        return;
    }
    
    foreach (var c in cases)
        Console.WriteLine($"[{c.Id}] {c.CaseNumber} - {c.Establishment?.Name} ({c.Status})");
    Console.WriteLine();
    
    Console.Write("Select Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId) || !cases.Any(c => c.Id == caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Action (short title): ");
    var action = Console.ReadLine() ?? "";
    
    Console.Write("Description: ");
    var description = Console.ReadLine() ?? "";
    
    Console.Write("Due Date (YYYY-MM-DD): ");
    if (!DateTime.TryParse(Console.ReadLine(), out var dueDate))
    {
        Console.WriteLine("Invalid date format.");
        PressAnyKey();
        return;
    }
    
    try
    {
        var followUp = await inspectionService.CreateFollowUpAsync(caseId, action, description, dueDate);
        Console.WriteLine();
        Console.WriteLine($"✓ Follow-up created successfully (ID: {followUp.Id})");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Error: {ex.Message}");
    }
    
    PressAnyKey();
}

async Task ManageFollowUpsFlow()
{
    while (true)
    {
        Console.Clear();
        PrintHeader();
        Console.WriteLine("                    MANAGE FOLLOW-UPS");
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        Console.WriteLine();
        Console.WriteLine("  1. View Pending Follow-Ups");
        Console.WriteLine("  2. View Completed Follow-Ups");
        Console.WriteLine("  3. Complete a Follow-Up");
        Console.WriteLine("  4. Initiate Re-inspection from Completed Follow-Up");
        Console.WriteLine();
        Console.WriteLine("  0. Back");
        Console.WriteLine();
        Console.Write("Select: ");
        
        var choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1": await ViewPendingFollowUps(); break;
            case "2": await ViewCompletedFollowUps(); break;
            case "3": await CompleteFollowUpProcess(); break;
            case "4": await InitiateReInspectionProcess(); break;
            case "0": return;
            default: ShowInvalidOption(); break;
        }
    }
}

async Task ViewCompletedFollowUps()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    COMPLETED FOLLOW-UPS");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var followUps = (await inspectionService.GetCompletedFollowUpsAsync()).ToList();
    
    if (!followUps.Any())
    {
        Console.WriteLine("No completed follow-up actions found.");
    }
    else
    {
        foreach (var f in followUps)
        {
            var reInsInfo = f.ReInspectionCaseId.HasValue ? $" [Re-inspected: {f.ReInspectionCase?.CaseNumber ?? f.ReInspectionCaseId.ToString()}]" : "";
            Console.WriteLine($"[{f.Id}] Case: {f.InspectionCase?.CaseNumber} | {f.InspectionCase?.Establishment?.Name}{reInsInfo}");
            Console.WriteLine($"    Action: {f.Action}");
            Console.WriteLine($"    Completed: {f.CompletedAt:yyyy-MM-dd} | Notes: {f.CompletionNotes}");
            Console.WriteLine();
        }
    }
    
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    PressAnyKey();
}

async Task CompleteFollowUpProcess()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    COMPLETE FOLLOW-UP");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var followUps = (await inspectionService.GetPendingFollowUpsAsync()).ToList();
    if (!followUps.Any())
    {
        Console.WriteLine("No pending follow-up actions.");
        PressAnyKey();
        return;
    }
    
    foreach (var f in followUps)
        Console.WriteLine($"[{f.Id}] Case: {f.InspectionCase?.CaseNumber} | Action: {f.Action} | Due: {f.DueDate:yyyy-MM-dd}");
    Console.WriteLine();
    
    Console.Write("Enter Follow-Up ID to complete: ");
    if (!int.TryParse(Console.ReadLine(), out var followUpId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Enter completion notes: ");
    var notes = Console.ReadLine() ?? "";
    
    var (success, message) = await inspectionService.CompleteFollowUpAsync(followUpId, notes, currentUser!.Id);
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

async Task InitiateReInspectionProcess()
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    INITIATE RE-INSPECTION");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var followUps = (await inspectionService.GetCompletedFollowUpsAsync())
        .Where(f => !f.ReInspectionCaseId.HasValue)
        .ToList();
        
    if (!followUps.Any())
    {
        Console.WriteLine("No completed follow-ups available for re-inspection.");
        PressAnyKey();
        return;
    }
    
    foreach (var f in followUps)
        Console.WriteLine($"[{f.Id}] Case: {f.InspectionCase?.CaseNumber} | Action: {f.Action} | Completed: {f.CompletedAt:yyyy-MM-dd}");
    Console.WriteLine();
    
    Console.Write("Enter Follow-Up ID to initiate re-inspection: ");
    if (!int.TryParse(Console.ReadLine(), out var followUpId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    var (success, message, reCase) = await inspectionService.InitiateReInspectionAsync(followUpId, currentUser!.Id);
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

#endregion

#region Inspector Operations

async Task ViewMyTeamsCases(int teamId)
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    MY TEAM'S CASES");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetCasesForInspectorAsync(teamId)).ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No cases assigned to your team.");
    }
    else
    {
        foreach (var c in cases)
        {
            Console.WriteLine($"[{c.Id}] {c.CaseNumber} | {c.Establishment?.Name ?? "N/A"}");
            Console.WriteLine($"    Priority: {c.Priority} | Status: {c.Status}");
            Console.WriteLine($"    {Truncate(c.Description, 55)}");
            Console.WriteLine();
        }
    }
    
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    PressAnyKey();
}

async Task StartCase(int teamId)
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    START CASE (IN PROGRESS)");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetCasesForInspectorAsync(teamId))
        .Where(c => c.Status == InspectionStatus.Assigned)
        .ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No assigned cases ready to start.");
        PressAnyKey();
        return;
    }
    
    foreach (var c in cases)
        Console.WriteLine($"[{c.Id}] {c.CaseNumber} - {c.Establishment?.Name ?? "N/A"}");
    Console.WriteLine();
    
    Console.Write("Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    var (success, message) = await inspectionService.UpdateStatusAsync(caseId, InspectionStatus.InProgress, currentUser!.Id);
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

async Task CompleteCase(int teamId)
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    COMPLETE CASE");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetCasesForInspectorAsync(teamId))
        .Where(c => c.Status == InspectionStatus.InProgress)
        .ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No in-progress cases to complete.");
        PressAnyKey();
        return;
    }
    
    foreach (var c in cases)
        Console.WriteLine($"[{c.Id}] {c.CaseNumber} - {c.Establishment?.Name ?? "N/A"}");
    Console.WriteLine();
    
    Console.Write("Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Completion notes (optional): ");
    var notes = Console.ReadLine();
    
    var (success, message) = await inspectionService.UpdateStatusAsync(caseId, InspectionStatus.Completed, currentUser!.Id, notes);
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

async Task RecordViolation(int teamId)
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("                    RECORD VIOLATION");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
    
    var cases = (await inspectionService.GetCasesForInspectorAsync(teamId))
        .Where(c => c.Status == InspectionStatus.InProgress)
        .ToList();
    
    if (!cases.Any())
    {
        Console.WriteLine("No in-progress cases. Start a case first.");
        PressAnyKey();
        return;
    }
    
    foreach (var c in cases)
        Console.WriteLine($"[{c.Id}] {c.CaseNumber} - {c.Establishment?.Name ?? "N/A"}");
    Console.WriteLine();
    
    Console.Write("Case ID: ");
    if (!int.TryParse(Console.ReadLine(), out var caseId))
    {
        Console.WriteLine("Invalid ID.");
        PressAnyKey();
        return;
    }
    
    // Verify access
    if (!await inspectionService.CanInspectorAccessCaseAsync(caseId, teamId))
    {
        Console.WriteLine("You can only record violations for your team's cases.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Violation Code: ");
    var code = Console.ReadLine() ?? "";
    
    Console.Write("Description: ");
    var desc = Console.ReadLine() ?? "";
    
    Console.WriteLine("Severity: 1-Minor, 2-Moderate, 3-Serious, 4-Critical");
    Console.Write("Select: ");
    if (!int.TryParse(Console.ReadLine(), out var sevVal) || !Enum.IsDefined(typeof(ViolationSeverity), sevVal))
    {
        Console.WriteLine("Invalid severity.");
        PressAnyKey();
        return;
    }
    
    Console.Write("Location: ");
    var location = Console.ReadLine() ?? "";
    
    Console.Write("Corrective Action (optional): ");
    var action = Console.ReadLine();
    
    var (success, message, violation) = await inspectionService.RecordViolationAsync(
        caseId, code, desc, (ViolationSeverity)sevVal, location, currentUser!.Id, teamId, action);
    
    Console.WriteLine();
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
    
    PressAnyKey();
}

#endregion

#region Helper Methods

void PrintHeader()
{
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine("           MUNICIPAL FIELD INSPECTION MANAGEMENT SYSTEM         ");
    Console.WriteLine("═══════════════════════════════════════════════════════════════");
    Console.WriteLine();
}

void PrintUserInfo(string role, string? teamName = null)
{
    var info = $"{currentUser!.FirstName} {currentUser.LastName} [{role}]";
    if (!string.IsNullOrEmpty(teamName))
        info += $" - {teamName}";
    Console.WriteLine(info);
    Console.WriteLine("───────────────────────────────────────────────────────────────");
    Console.WriteLine();
}

void Logout()
{
    currentUser = null;
    Console.WriteLine("\nLogged out.");
}

void ShowInvalidOption()
{
    Console.WriteLine("\nInvalid option.");
    PressAnyKey();
}

void PressAnyKey()
{
    Console.WriteLine();
    Console.Write("Press any key to continue...");
    Console.ReadKey();
}

string Truncate(string text, int maxLength)
{
    if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
        return text ?? "";
    return text.Substring(0, maxLength) + "...";
}

static string ReadPassword()
{
    var password = new System.Text.StringBuilder();
    ConsoleKeyInfo key;
    
    do
    {
        key = Console.ReadKey(true);
        if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
        {
            password.Append(key.KeyChar);
            Console.Write("*");
        }
        else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
        {
            password.Remove(password.Length - 1, 1);
            Console.Write("\b \b");
        }
    } while (key.Key != ConsoleKey.Enter);
    
    return password.ToString();
}

#endregion
