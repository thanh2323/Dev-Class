using DevClass.Domain.Entities;
using DevClass.Domain.Interfaces.Repositories;

namespace DevClass.UnitTests.TestDoubles;

internal sealed class FakeRoomParticipantRepository : IRoomParticipantRepository
{
    public List<RoomParticipant> Participants { get; } = new();
    public int AddCalls { get; private set; }
    public int UpdateCalls { get; private set; }
    public int DeleteCalls { get; private set; }

    public Task<RoomParticipant?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return Task.FromResult(Participants.FirstOrDefault(participant => participant.Id == id && !participant.IsDeleted));
    }

    public Task<IEnumerable<RoomParticipant>> GetAllAsync(CancellationToken ct = default)
    {
        return Task.FromResult(Participants.Where(participant => !participant.IsDeleted).AsEnumerable());
    }

    public Task AddAsync(RoomParticipant entity, CancellationToken ct = default)
    {
        Participants.Add(entity);
        AddCalls++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(RoomParticipant entity, CancellationToken ct = default)
    {
        UpdateCalls++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        DeleteCalls++;
        var participant = Participants.FirstOrDefault(candidate => candidate.Id == id);
        if (participant != null)
        {
            participant.IsDeleted = true;
        }

        return Task.CompletedTask;
    }

    public Task<RoomParticipant?> GetByRoomAndUserAsync(Guid roomId, Guid userId, CancellationToken ct = default)
    {
        return Task.FromResult(Participants.FirstOrDefault(participant =>
            participant.RoomId == roomId &&
            participant.UserId == userId &&
            !participant.IsDeleted));
    }

    public Task<IEnumerable<RoomParticipant>> GetByRoomAsync(Guid roomId, CancellationToken ct = default)
    {
        return Task.FromResult(
            Participants.Where(participant => participant.RoomId == roomId && !participant.IsDeleted)
                .AsEnumerable());
    }

    public Task<IEnumerable<RoomParticipant>> GetByUserAsync(Guid userId, CancellationToken ct = default)
    {
        return Task.FromResult(
            Participants.Where(participant => participant.UserId == userId && !participant.IsDeleted)
                .AsEnumerable());
    }
}
