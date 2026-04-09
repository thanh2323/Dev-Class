using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class Session : BaseEntity
{
    private Session() { }

    public Session(
        Guid roomId,
        string title,
        string language)
    {
        if (roomId == Guid.Empty)
            throw new ArgumentException("Room is required", nameof(roomId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Session title is required", nameof(title));

        if (string.IsNullOrWhiteSpace(language))
            throw new ArgumentException("Language is required", nameof(language));

        RoomId = roomId;
        Title = title.Trim();
        Language = language.Trim().ToLowerInvariant();
        Status = SessionStatus.Inactive;
        InteractiveModeEnabled = false;
    }

    public Guid RoomId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Language { get; private set; } = string.Empty;
    public SessionStatus Status { get; private set; }
    public bool InteractiveModeEnabled { get; private set; }
    public DateTime? LastActivatedAt { get; private set; }
    public DateTime? LastEndedAt { get; private set; }

    public Room Room { get; private set; } = null!;
    public ICollection<CodeState> CodeStates { get; private set; } = new List<CodeState>();
    public ICollection<CodeChange> CodeChanges { get; private set; } = new List<CodeChange>();
    public ICollection<Message> Messages { get; private set; } = new List<Message>();
    public ICollection<SupportRequest> SupportRequests { get; private set; } = new List<SupportRequest>();
    public ICollection<SessionHighlightPermission> HighlightPermissions { get; private set; } = new List<SessionHighlightPermission>();

    public void Activate()
    {
        Status = SessionStatus.Active;
        LastActivatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void End()
    {
        Status = SessionStatus.Inactive;
        LastEndedAt = DateTime.UtcNow;
        InteractiveModeEnabled = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ToggleInteractiveMode(bool enabled)
    {
        InteractiveModeEnabled = enabled;
        UpdatedAt = DateTime.UtcNow;
    }
}