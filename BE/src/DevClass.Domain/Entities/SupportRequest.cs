using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class SupportRequest : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid StudentUserId { get; set; }
    public SupportRequestStatus Status { get; set; }
    public DateTime RaisedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    public Session Session { get; set; } = null!;
    public User StudentUser { get; set; } = null!;
}
