using DevClass.Domain.Enums;

namespace DevClass.Domain.Entities;

public class User : BaseEntity
{
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public IdentityType IdentityType { get; set; }

    public ICollection<Room> HostedRooms { get; set; } = new List<Room>();
    public ICollection<RoomParticipant> RoomParticipations { get; set; } = new List<RoomParticipant>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<CodeChange> CodeChanges { get; set; } = new List<CodeChange>();
}