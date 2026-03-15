namespace MunicipalInspectOps.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;

public class StatusHistoryRepository
{
    private readonly MunicipalInspectDbContext _context;

    public StatusHistoryRepository(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StatusHistory>> GetByCaseIdAsync(int caseId)
    {
        return await _context.StatusHistories
            .Include(sh => sh.ChangedBy)
            .Where(sh => sh.InspectionCaseId == caseId)
            .OrderByDescending(sh => sh.ChangedAt)
            .ToListAsync();
    }

    public async Task<StatusHistory> AddAsync(StatusHistory statusHistory)
    {
        _context.StatusHistories.Add(statusHistory);
        await _context.SaveChangesAsync();
        return statusHistory;
    }
}
