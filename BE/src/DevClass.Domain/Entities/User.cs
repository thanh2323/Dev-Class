using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class User : BaseEntity
{
    public string DisplayName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PasswordHash { get; set; }
    public IdentityType IdentityType { get; set; }

    // Room ownership
    public ICollection<Room> OwnedRooms { get; set; } = new List<Room>();

    // Room participation
    public ICollection<RoomParticipant> RoomParticipations { get; set; } = new List<RoomParticipant>();

    // Workspace ownership
    public ICollection<CodeState> CodeStates { get; set; } = new List<CodeState>();

    // Code changes made by this user (as actor)
    public ICollection<CodeChange> ActorCodeChanges { get; set; } = new List<CodeChange>();

    // Code changes on this user's workspace
    public ICollection<CodeChange> WorkspaceCodeChanges { get; set; } = new List<CodeChange>();

    // Messages sent
    public ICollection<Message> Messages { get; set; } = new List<Message>();

    // Support requests raised
    public ICollection<SupportRequest> SupportRequests { get; set; } = new List<SupportRequest>();

    // Refresh tokens
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    // Highlight permissions
    public ICollection<SessionHighlightPermission> HighlightPermissions { get; set; } = new List<SessionHighlightPermission>();
}
