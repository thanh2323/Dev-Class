namespace DevClass.Domain.Interfaces;

public interface ITokenService
{
    Task<(string accessToken, string refreshToken)> GenerateTokensAsync(Guid userId, string role);
    Task<(Guid userId, string role)?> ValidateAccessTokenAsync(string token);
    Task<string> RefreshTokenAsync(string refreshToken);
    Task RevokeTokenAsync(string refreshToken);
}