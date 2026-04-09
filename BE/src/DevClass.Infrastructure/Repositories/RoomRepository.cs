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

    public void Update(Room entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.Rooms.Update(entity);
    }

    public void Delete(Guid id)
    {
        var entity = _context.Rooms.Find(new object[] { id });
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
        }
    }

    public async Task<IEnumerable<Room>> GetActiveRoomsAsync(CancellationToken ct = default)
    {
        return await _context.Rooms
            .Where(r => r.IsActive && !r.IsDeleted)
            .Include(r => r.Host)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Room>> GetRoomsByHostAsync(Guid hostUserId, CancellationToken ct = default)
    {
        return await _context.Rooms
            .Where(r => r.HostUserId == hostUserId && !r.IsDeleted)
            .ToListAsync(ct);
    }

    public async Task<Room?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Rooms
            .Include(r => r.Participants)
            .ThenInclude(p => p.User)
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted, ct);
    }
}