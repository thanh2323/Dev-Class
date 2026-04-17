using DevClass.Application.Features.Auth.Commands.Register;
using DevClass.Application.Shared;
using DevClass.Domain.Entities;
using DevClass.Domain.Enums;
using DevClass.UnitTests.TestDoubles;

namespace DevClass.UnitTests.Application.Auth;

public class RegisterHandlerTests
{
    [Fact]
    public async Task Register_WithValidData_ReturnsSuccess()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new RegisterHandler(userRepository, tokenService);

        var result = await handler.Handle(
            new RegisterCommand("newuser@example.com", "password123", "New User"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("newuser@example.com", result.Value.Email);
        Assert.Equal("New User", result.Value.DisplayName);
        Assert.Equal("User", result.Value.Role);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsFailure()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new RegisterHandler(userRepository, tokenService);

        userRepository.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = "existing@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            DisplayName = "Existing User",
            IdentityType = IdentityType.Registered
        });

        var result = await handler.Handle(
            new RegisterCommand("existing@example.com", "password123", "New User"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal("EMAIL_EXISTS", result.Error.Code);
    }

    [Fact]
    public async Task Register_WithNewEmail_ReturnsSuccess()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new RegisterHandler(userRepository, tokenService);

        var result = await handler.Handle(
            new RegisterCommand("unique@example.com", "password123"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Register_WithMissingDisplayName_UsesEmailPrefix()
    {
        var userRepository = new FakeUserRepository();
        var tokenService = new FakeTokenService();
        var handler = new RegisterHandler(userRepository, tokenService);

        var result = await handler.Handle(
            new RegisterCommand("john.doe@example.com", "password123"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("john.doe", result.Value.DisplayName);
    }
}