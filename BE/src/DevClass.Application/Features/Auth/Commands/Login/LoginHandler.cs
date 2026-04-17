using DevClass.Application.Features.Auth.Commands.Register;
using DevClass.Application.Shared;
using DevClass.Domain.Interfaces;
using DevClass.Domain.Interfaces.Repositories;
using MediatR;

namespace DevClass.Application.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, Result<AuthResult>>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public LoginHandler(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResult>> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, ct);
        if (user == null)
            return Result<AuthResult>.Failure(new Error("INVALID_CREDENTIALS", "Invalid email or password"));

        if (string.IsNullOrEmpty(user.PasswordHash))
            return Result<AuthResult>.Failure(new Error("INVALID_CREDENTIALS", "Invalid email or password"));

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Result<AuthResult>.Failure(new Error("INVALID_CREDENTIALS", "Invalid email or password"));

        var role = user.IdentityType == Domain.Enums.IdentityType.Guest ? "Guest" : "User";
        var (accessToken, refreshToken) = await _tokenService.GenerateTokensAsync(user.Id, role);

        return Result<AuthResult>.Success(new AuthResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            UserId = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Role = role
        });
    }
}