namespace MunicipalInspectOps.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Enums;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;

public class InspectionCaseRepository
{
    private readonly MunicipalInspectDbContext _context;

    public InspectionCaseRepository(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task<InspectionCase?> GetByIdAsync(int id)
    {
        return await _context.InspectionCases
            .Include(c => c.Establishment)
                .ThenInclude(e => e!.District)
            .Include(c => c.Establishment)
                .ThenInclude(e => e!.Category)
            .Include(c => c.AssignedTeam)
            .Include(c => c.CreatedBy)
            .Include(c => c.Violations)
            .Include(c => c.StatusHistory)
                .ThenInclude(sh => sh.ChangedBy)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<InspectionCase?> GetByCaseNumberAsync(string caseNumber)
    {
        return await _context.InspectionCases
            .Include(c => c.Establishment)
            .FirstOrDefaultAsync(c => c.CaseNumber == caseNumber);
    }

    public async Task<IEnumerable<InspectionCase>> GetOpenCasesAsync()
    {
        return await _context.InspectionCases
            .Include(c => c.Establishment)
                .ThenInclude(e => e!.District)
            .Include(c => c.Establishment)
                .ThenInclude(e => e!.Category)
            .Include(c => c.AssignedTeam)
            .Where(c => c.Status != InspectionStatus.Closed && c.Status != InspectionStatus.Cancelled)
            .OrderByDescending(c => c.Priority)
            .ThenBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<InspectionCase>> GetByEstablishmentAsync(int establishmentId)
    {
        return await _context.InspectionCases
            .Include(c => c.AssignedTeam)
            .Where(c => c.EstablishmentId == establishmentId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<InspectionCase>> GetByTeamAsync(int teamId)
    {
        return await _context.InspectionCases
            .Include(c => c.Establishment)
            .Where(c => c.AssignedTeamId == teamId)
            .OrderByDescending(c => c.Priority)
            .ThenBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<InspectionCase> AddAsync(InspectionCase inspectionCase)
    {
        _context.InspectionCases.Add(inspectionCase);
        await _context.SaveChangesAsync();
        return inspectionCase;
    }

    public async Task UpdateAsync(InspectionCase inspectionCase)
    {
        _context.InspectionCases.Update(inspectionCase);
        await _context.SaveChangesAsync();
    }

    public async Task<string> GenerateCaseNumberAsync()
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.InspectionCases
            .CountAsync(c => c.CreatedAt.Year == year);
        return $"INS-{year}-{(count + 1):D5}";
    }
}
