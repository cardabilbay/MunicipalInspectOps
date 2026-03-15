namespace MunicipalInspectOps.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;

public class ViolationRepository
{
    private readonly MunicipalInspectDbContext _context;

    public ViolationRepository(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task<ViolationRecord?> GetByIdAsync(int id)
    {
        return await _context.ViolationRecords
            .Include(v => v.InspectionCase)
            .Include(v => v.InspectionVisit)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<IEnumerable<ViolationRecord>> GetByCaseIdAsync(int caseId)
    {
        return await _context.ViolationRecords
            .Where(v => v.InspectionCaseId == caseId)
            .OrderByDescending(v => v.Severity)
            .ThenBy(v => v.CreatedAt)
            .ToListAsync();
    }

    public async Task<ViolationRecord> AddAsync(ViolationRecord violation)
    {
        _context.ViolationRecords.Add(violation);
        await _context.SaveChangesAsync();
        return violation;
    }

    public async Task UpdateAsync(ViolationRecord violation)
    {
        _context.ViolationRecords.Update(violation);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<ViolationRecord>> GetUnresolvedAsync()
    {
        return await _context.ViolationRecords
            .Include(v => v.InspectionCase)
                .ThenInclude(c => c!.Establishment)
            .Where(v => !v.IsResolved)
            .OrderByDescending(v => v.Severity)
            .ToListAsync();
    }
}
