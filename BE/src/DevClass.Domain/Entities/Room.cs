using DevClass.Domain.Entities;

namespace DevClass.Domain.Entities;

public class Room : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid HostUserId { get; set; }
    public string Language { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public User Host { get; set; } = null!;
    public ICollection<RoomParticipant> Participants { get; set; } = new List<RoomParticipant>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}