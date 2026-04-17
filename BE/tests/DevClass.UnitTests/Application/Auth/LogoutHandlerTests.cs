using DevClass.Application.Features.Auth.Commands.Logout;
using DevClass.Application.Shared;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Auth;

public class LogoutHandlerTests
{
    [Fact]
    public async Task Logout_WithValidToken_ReturnsSuccess()
    {
        var tokenService = new FakeTokenService();
        var handler = new LogoutHandler(tokenService);

        var result = await handler.Handle(
            new LogoutCommand("refresh_token_123"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Contains("refresh_token_123", tokenService.RevokedTokens);
    }

    [Fact]
    public async Task Logout_WithInvalidToken_ReturnsSuccess()
    {
        var tokenService = new FakeTokenService();
        var handler = new LogoutHandler(tokenService);

        var result = await handler.Handle(
            new LogoutCommand(""),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
    }
}