using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces;

namespace DevClass.Domain.Interfaces.Repositories;

public interface IRoomRepository : IRepository<Room>
{
    Task<IEnumerable<Room>> GetActiveRoomsAsync(CancellationToken ct = default);
    Task<IEnumerable<Room>> GetRoomsByHostAsync(Guid hostUserId, CancellationToken ct = default);
    Task<Room?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default);
}