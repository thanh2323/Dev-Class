namespace DevClass.Domain.Entities;

public class CodeState : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid WorkspaceUserId { get; set; }
    public string Language { get; set; } = string.Empty;
    public string CodeContent { get; set; } = string.Empty;
    public DateTime? LastSyncedFromMentorAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    public Session Session { get; set; } = null!;
    public User WorkspaceUser { get; set; } = null!;
}