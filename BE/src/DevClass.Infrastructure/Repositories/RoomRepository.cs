using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;
using DevClass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DevClass.Infrastructure.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly DevClassDbContext _context;

    public RoomRepository(DevClassDbContext context)
    {
        _context = context;
    }

    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Rooms.FindAsync(new object[] { id }, ct);
    }

    public async Task<IEnumerable<Room>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Rooms.Where(r => !r.IsDeleted).ToListAsync(ct);
    }

    public async Task AddAsync(Room entity, CancellationToken ct = default)
    {
        await _context.Rooms.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Room entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.Rooms.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _context.Rooms.FindAsync(new object[] { id }, ct);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);
        }
    }

    public async Task<Room?> GetByCodeAsync(string roomCode, CancellationToken ct = default)
    {
        return await _context.Rooms
            .Include(r => r.Participants)
            .FirstOrDefaultAsync(
                r => r.RoomCode == roomCode && !r.IsDeleted,
                ct);
    }

    public async Task<bool> ExistsByCodeAsync(string roomCode, CancellationToken ct = default)
    {
        return await _context.Rooms.AnyAsync(r => r.RoomCode == roomCode && !r.IsDeleted, ct);
    }

    public async Task<IEnumerable<Room>> GetByOwnerAsync(Guid ownerUserId, CancellationToken ct = default)
    {
        return await _context.Rooms
            .Where(r => r.OwnerUserId == ownerUserId && !r.IsDeleted)
            .ToListAsync(ct);
    }

    public async Task<Room?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Rooms
            .Include(r => r.Owner)
            .Include(r => r.Participants)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);
    }
}
