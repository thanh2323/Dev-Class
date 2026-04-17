namespace DevClass.Domain.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    bool IsAuthenticated { get; }
    string? Role { get; }
    bool IsGuest { get; }
}