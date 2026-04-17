using DevClass.Application.Features.Auth.Commands.Login;
using DevClass.Application.Shared;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.Domain.Interfaces.Repositories;
using DevClass.UnitTests.TestDoubles;
using MediatR;

namespace DevClass.UnitTests.Application.Auth;

public class LoginHandlerTests
{
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsSuccess()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new LoginHandler(userRepository, tokenService);

        var userId = Guid.NewGuid();
        userRepository.Users.Add(new User
        {
            Id = userId,
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
            DisplayName = "Test User",
            IdentityType = IdentityType.Registered
        });

        var result = await handler.Handle(
            new LoginCommand("test@example.com", "password123"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotEmpty(result.Value.AccessToken);
        Assert.NotEmpty(result.Value.RefreshToken);
    }

    [Fact]
    public async Task Login_WithInvalidEmail_ReturnsFailure()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new LoginHandler(userRepository, tokenService);

        var result = await handler.Handle(
            new LoginCommand("notfound@example.com", "password123"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("INVALID_CREDENTIALS", result.Error.Code);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsFailure()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new LoginHandler(userRepository, tokenService);

        var userId = Guid.NewGuid();
        userRepository.Users.Add(new User
        {
            Id = userId,
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correctpassword"),
            DisplayName = "Test User",
            IdentityType = IdentityType.Registered
        });

        var result = await handler.Handle(
            new LoginCommand("test@example.com", "wrongpassword"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("INVALID_CREDENTIALS", result.Error.Code);
    }

    [Fact]
    public async Task Login_WithEmptyPassword_ReturnsFailure()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new LoginHandler(userRepository, tokenService);

        var userId = Guid.NewGuid();
        userRepository.Users.Add(new User
        {
            Id = userId,
            Email = "guest@example.com",
            PasswordHash = null,
            DisplayName = "Guest User",
            IdentityType = IdentityType.Guest
        });

        var result = await handler.Handle(
            new LoginCommand("guest@example.com", ""),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("INVALID_CREDENTIALS", result.Error.Code);
    }

    [Fact]
    public async Task Login_WithGuestUser_ReturnsGuestRole()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new LoginHandler(userRepository, tokenService);

        var userId = Guid.NewGuid();
        userRepository.Users.Add(new User
        {
            Id = userId,
            Email = "guest@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("guestpass"),
            DisplayName = "Guest User",
            IdentityType = IdentityType.Guest
        });

        var result = await handler.Handle(
            new LoginCommand("guest@example.com", "guestpass"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Guest", result.Value.Role);
    }

    [Fact]
    public async Task Login_WithEmptyEmail_ReturnsFailure()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new LoginHandler(userRepository, tokenService);

        var result = await handler.Handle(
            new LoginCommand("", "password123"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("INVALID_CREDENTIALS", result.Error.Code);
    }
}