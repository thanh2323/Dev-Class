using DevClass.Application.Features.Auth.Commands.RefreshToken;
using DevClass.Application.Shared;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Auth;

public class RefreshTokenHandlerTests
{
    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewAccessToken()
    {
        var tokenService = new FakeTokenService();
        var handler = new RefreshTokenHandler(tokenService);

        var result = await handler.Handle(
            new RefreshTokenCommand("refresh_valid_token"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    [Fact]
    public async Task Refresh_WithExpiredToken_ReturnsFailure()
    {
        var tokenService = new FakeTokenService();
        tokenService.RefreshTokenResponses.Enqueue("error: Invalid or expired refresh token");
        var handler = new RefreshTokenHandler(tokenService);

        var result = await handler.Handle(
            new RefreshTokenCommand("expired_token"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("INVALID_REFRESH_TOKEN", result.Error.Code);
    }

    [Fact]
    public async Task Refresh_WithInvalidToken_ReturnsFailure()
    {
        var tokenService = new FakeTokenService();
        var handler = new RefreshTokenHandler(tokenService);

        var result = await handler.Handle(
            new RefreshTokenCommand("invalid_token"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("INVALID_REFRESH_TOKEN", result.Error.Code);
    }
}