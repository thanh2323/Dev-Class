using DevClass.Domain.Enums;

namespace DevClass.Application.Features.Participants.DTOs;

public class ParticipantDto
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public ParticipantRole Role { get; set; }
    public MembershipStatus MembershipStatus { get; set; }
    public DateTime? JoinedAt { get; set; }
}
