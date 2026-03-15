namespace MunicipalInspectOps.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;

public class EstablishmentRepository
{
    private readonly MunicipalInspectDbContext _context;

    public EstablishmentRepository(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task<Establishment?> GetByIdAsync(int id)
    {
        return await _context.Establishments
            .Include(e => e.District)
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Establishment>> GetAllAsync()
    {
        return await _context.Establishments
            .Include(e => e.District)
            .Include(e => e.Category)
            .Where(e => e.IsActive)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Establishment>> GetByDistrictAsync(int districtId)
    {
        return await _context.Establishments
            .Include(e => e.Category)
            .Where(e => e.DistrictId == districtId && e.IsActive)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<Establishment> AddAsync(Establishment establishment)
    {
        _context.Establishments.Add(establishment);
        await _context.SaveChangesAsync();
        return establishment;
    }
}
