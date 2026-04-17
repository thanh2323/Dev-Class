using DevClass.Application.Shared;
using DevClass.Domain.Interfaces;
using MediatR;

namespace DevClass.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken) : MediatR.IRequest<Result>;

public class LogoutHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly ITokenService _tokenService;

    public LogoutHandler(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken ct)
    {
        await _tokenService.RevokeTokenAsync(request.RefreshToken);
        return Result.Success();
    }
}