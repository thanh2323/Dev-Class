namespace DevClass.Application.Features.Rooms.DTOs;

public class RoomDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerUserId { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public bool IsGuestRoom { get; set; }
    public DateTime CreatedAt { get; set; }
}
