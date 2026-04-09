using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;
using DevClass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DevClass.Infrastructure.Repositories;

public class RoomParticipantRepository : IRoomParticipantRepository
{
    private readonly DevClassDbContext _context;

    public RoomParticipantRepository(DevClassDbContext context)
    {
        _context = context;
    }

    public async Task<RoomParticipant?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.RoomParticipants.FindAsync(new object[] { id }, ct);
    }

    public async Task<IEnumerable<RoomParticipant>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.RoomParticipants.Where(rp => !rp.IsDeleted).ToListAsync(ct);
    }

    public async Task AddAsync(RoomParticipant entity, CancellationToken ct = default)
    {
        await _context.RoomParticipants.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(RoomParticipant entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _context.RoomParticipants.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _context.RoomParticipants.FindAsync(new object[] { id }, ct);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);
        }
    }

    public async Task<RoomParticipant?> GetByRoomAndUserAsync(Guid roomId, Guid userId, CancellationToken ct = default)
    {
        return await _context.RoomParticipants
            .FirstOrDefaultAsync(rp => rp.RoomId == roomId && rp.UserId == userId && !rp.IsDeleted, ct);
    }

    public async Task<IEnumerable<RoomParticipant>> GetByRoomAsync(Guid roomId, CancellationToken ct = default)
    {
        return await _context.RoomParticipants
            .Include(rp => rp.User)
            .Where(rp => rp.RoomId == roomId && !rp.IsDeleted)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<RoomParticipant>> GetByUserAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.RoomParticipants
            .Include(rp => rp.Room)
            .Where(rp => rp.UserId == userId && !rp.IsDeleted)
            .ToListAsync(ct);
    }
}
