using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces;

namespace DevClass.Domain.Interfaces.Repositories;

public interface IRoomParticipantRepository : IRepository<RoomParticipant>
{
    Task<RoomParticipant?> GetByRoomAndUserAsync(Guid roomId, Guid userId, CancellationToken ct = default);
    Task<IEnumerable<RoomParticipant>> GetByRoomAsync(Guid roomId, CancellationToken ct = default);
    Task<IEnumerable<RoomParticipant>> GetByUserAsync(Guid userId, CancellationToken ct = default);
}