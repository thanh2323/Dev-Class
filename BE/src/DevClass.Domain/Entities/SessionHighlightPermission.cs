using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class SessionHighlightPermission : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid StudentUserId { get; set; }
    public HighlightPermissionStatus Status { get; set; }
    public string? HighlightColor { get; set; }
    public DateTime? RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public Session Session { get; set; } = null!;
    public User StudentUser { get; set; } = null!;
}
