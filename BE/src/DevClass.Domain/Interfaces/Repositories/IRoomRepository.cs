using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces;

namespace DevClass.Domain.Interfaces.Repositories;

public interface IRoomRepository : IRepository<Room>
{
    Task<Room?> GetByCodeAsync(string roomCode, CancellationToken ct = default);
    Task<bool> ExistsByCodeAsync(string roomCode, CancellationToken ct = default);
    Task<IEnumerable<Room>> GetByOwnerAsync(Guid ownerUserId, CancellationToken ct = default);
    Task<Room?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default);
}
