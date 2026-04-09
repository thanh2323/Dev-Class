using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;
using DevClass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DevClass.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DevClassDbContext _context;

    public UserRepository(DevClassDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Users.FindAsync(new object[] { id }, ct);
    }

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Users.Where(u => !u.IsDeleted).ToListAsync(ct);
    }

    public async Task AddAsync(User entity, CancellationToken ct = default)
    {
        await _context.Users.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(User entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _context.Users.FindAsync(new object[] { id }, ct);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);
        }
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted, ct);
    }

    public async Task<User?> GetByIdWithRoomsAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Users
            .Include(u => u.OwnedRooms)
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);
    }
}
