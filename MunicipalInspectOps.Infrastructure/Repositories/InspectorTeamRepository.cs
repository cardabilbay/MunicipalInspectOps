namespace MunicipalInspectOps.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;

public class InspectorTeamRepository
{
    private readonly MunicipalInspectDbContext _context;

    public InspectorTeamRepository(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task<InspectorTeam?> GetByIdAsync(int id)
    {
        return await _context.InspectorTeams
            .Include(t => t.District)
            .Include(t => t.TeamLeader)
            .Include(t => t.Members)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<InspectorTeam>> GetAllAsync()
    {
        return await _context.InspectorTeams
            .Include(t => t.District)
            .Include(t => t.TeamLeader)
            .Where(t => t.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<InspectorTeam>> GetByDistrictAsync(int districtId)
    {
        return await _context.InspectorTeams
            .Include(t => t.TeamLeader)
            .Where(t => t.DistrictId == districtId && t.IsActive)
            .ToListAsync();
    }
}
