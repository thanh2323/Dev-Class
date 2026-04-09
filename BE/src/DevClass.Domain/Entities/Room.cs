namespace DevClass.Domain.Entities;

public class Room : BaseEntity
{

    public Room(
        string title,
        string? description,
        Guid ownerUserId,
        string roomCode,
        bool isGuestRoom = false)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Room title is required", nameof(title));
        }

        if (ownerUserId == Guid.Empty)
        {
            throw new ArgumentException("Room owner is required", nameof(ownerUserId));
        }

        if (string.IsNullOrWhiteSpace(roomCode))
        {
            throw new ArgumentException("Room code is required", nameof(roomCode));
        }

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        OwnerUserId = ownerUserId;
        RoomCode = roomCode.Trim().ToUpperInvariant();
        IsGuestRoom = isGuestRoom;

        Participants.Add(RoomParticipant.CreateMentorOwner(Id, ownerUserId));
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid OwnerUserId { get; private set; }
    public string RoomCode { get; private set; } = string.Empty;
    public bool IsGuestRoom { get; private set; }

    public User Owner { get; private set; } = null!;
    public ICollection<RoomParticipant> Participants { get; private set; } = new List<RoomParticipant>();
    public ICollection<Session> Sessions { get; private set; } = new List<Session>();
}
