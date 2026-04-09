using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;

namespace DevClass.UnitTests.TestDoubles;

internal sealed class FakeRoomRepository : IRoomRepository
{
    public List<Room> Rooms { get; } = new();
    public Queue<bool> ExistsByCodeResponses { get; } = new();
    public int AddCalls { get; private set; }
    public int UpdateCalls { get; private set; }
    public int DeleteCalls { get; private set; }

    public Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Rooms.FirstOrDefault(room => room.Id == id && !room.IsDeleted));
    }

    public Task<IEnumerable<Room>> GetAllAsync(CancellationToken ct = default)
    {
        return Task.FromResult(Rooms.Where(room => !room.IsDeleted).AsEnumerable());
    }

    public Task AddAsync(Room entity, CancellationToken ct = default)
    {
        Rooms.Add(entity);
        AddCalls++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Room entity, CancellationToken ct = default)
    {
        UpdateCalls++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        DeleteCalls++;
        var room = Rooms.FirstOrDefault(candidate => candidate.Id == id);
        if (room != null)
        {
            room.IsDeleted = true;
        }

        return Task.CompletedTask;
    }

    public Task<Room?> GetByCodeAsync(string roomCode, CancellationToken ct = default)
    {
        return Task.FromResult(
            Rooms.FirstOrDefault(room =>
                string.Equals(room.RoomCode, roomCode, StringComparison.OrdinalIgnoreCase) &&
                !room.IsDeleted));
    }

    public Task<bool> ExistsByCodeAsync(string roomCode, CancellationToken ct = default)
    {
        if (ExistsByCodeResponses.Count > 0)
        {
            return Task.FromResult(ExistsByCodeResponses.Dequeue());
        }

        return Task.FromResult(Rooms.Any(room =>
            string.Equals(room.RoomCode, roomCode, StringComparison.OrdinalIgnoreCase) &&
            !room.IsDeleted));
    }

    public Task<IEnumerable<Room>> GetByOwnerAsync(Guid ownerUserId, CancellationToken ct = default)
    {
        return Task.FromResult(
            Rooms.Where(room => room.OwnerUserId == ownerUserId && !room.IsDeleted).AsEnumerable());
    }

    public Task<Room?> GetByIdWithParticipantsAsync(Guid id, CancellationToken ct = default)
    {
        return GetByIdAsync(id, ct);
    }
}
