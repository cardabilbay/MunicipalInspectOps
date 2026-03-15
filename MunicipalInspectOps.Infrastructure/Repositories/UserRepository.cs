namespace MunicipalInspectOps.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using MunicipalInspectOps.Core.Models;
using MunicipalInspectOps.Infrastructure.Data;

public class UserRepository
{
    private readonly MunicipalInspectDbContext _context;

    public UserRepository(MunicipalInspectDbContext context)
    {
        _context = context;
    }

    public async Task<AppUser?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.Role)
            .Include(u => u.InspectorTeam)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<AppUser?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .Include(u => u.Role)
            .Include(u => u.InspectorTeam)
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<AppUser?> AuthenticateAsync(string username, string passwordHash)
    {
        return await _context.Users
            .Include(u => u.Role)
            .Include(u => u.InspectorTeam)
            .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == passwordHash && u.IsActive);
    }

    public async Task<IEnumerable<AppUser>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.Role)
            .Where(u => u.IsActive)
            .ToListAsync();
    }

    public async Task<AppUser> AddAsync(AppUser user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(AppUser user)
    {
        user.LastLoginAt = DateTime.UtcNow;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string username)
    {
        return await _context.Users.AnyAsync(u => u.Username == username);
    }
}
