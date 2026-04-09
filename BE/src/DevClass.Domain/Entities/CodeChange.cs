using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class CodeChange : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public Guid ActorUserId { get; set; }
    public ChangeType ChangeType { get; set; }
    public int Position { get; set; }
    public string? Content { get; set; }

    public Session Session { get; set; } = null!;
    public User WorkspaceUser { get; set; } = null!;
    public User ActorUser { get; set; } = null!;
}