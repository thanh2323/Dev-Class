using DevClass.Domain.Interfaces;

namespace DevClass.UnitTests.TestDoubles;

internal sealed class FakeTokenService : ITokenService
{
    public List<string> GeneratedAccessTokens { get; } = new();
    public List<string> GeneratedRefreshTokens { get; } = new();
    public List<string> RevokedTokens { get; } = new();
    public Queue<string> RefreshTokenResponses { get; } = new();
    public Queue<(Guid userId, string role)?> ValidateResponses { get; } = new();

    public Task<(string accessToken, string refreshToken)> GenerateTokensAsync(Guid userId, string role)
    {
        var accessToken = $"access_{userId}_{role}_{Guid.NewGuid()}";
        var refreshToken = $"refresh_{userId}_{Guid.NewGuid()}";
        GeneratedAccessTokens.Add(accessToken);
        GeneratedRefreshTokens.Add(refreshToken);
        return Task.FromResult((accessToken, refreshToken));
    }

    public Task<(Guid userId, string role)?> ValidateAccessTokenAsync(string token)
    {
        if (ValidateResponses.Count > 0)
        {
            return Task.FromResult(ValidateResponses.Dequeue());
        }

        if (token.StartsWith("access_"))
        {
            var parts = token.Split('_');
            var userId = Guid.Parse(parts[1]);
            var role = parts[2];
            return Task.FromResult<(Guid userId, string role)?>((userId, role));
        }
        return Task.FromResult<(Guid userId, string role)?>(null);
    }

    public Task<string> RefreshTokenAsync(string refreshToken)
    {
        if (RefreshTokenResponses.Count > 0)
        {
            var response = RefreshTokenResponses.Dequeue();
            if (response.StartsWith("error:"))
            {
                throw new InvalidOperationException(response[7..]);
            }
            return Task.FromResult(response);
        }

        if (refreshToken.StartsWith("refresh_"))
        {
            return Task.FromResult($"new_access_{Guid.NewGuid()}");
        }
        throw new InvalidOperationException("Invalid or expired refresh token");
    }

    public Task RevokeTokenAsync(string refreshToken)
    {
        RevokedTokens.Add(refreshToken);
        return Task.CompletedTask;
    }
}