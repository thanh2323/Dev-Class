namespace DevClass.Domain.Entities;

public class Session : BaseEntity
{
    public Guid RoomId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public Enums.SessionStatus Status { get; set; }

    public Room Room { get; set; } = null!;
    public ICollection<CodeState> CodeStates { get; set; } = new List<CodeState>();
    public ICollection<CodeChange> CodeChanges { get; set; } = new List<CodeChange>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}