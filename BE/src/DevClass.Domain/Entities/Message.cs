using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class Message : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid UserId { get; set; }
    public MessageType MessageType { get; set; }
    public string Content { get; set; } = string.Empty;
    public int? LineNumber { get; set; }

    public Session Session { get; set; } = null!;
    public User User { get; set; } = null!;
}