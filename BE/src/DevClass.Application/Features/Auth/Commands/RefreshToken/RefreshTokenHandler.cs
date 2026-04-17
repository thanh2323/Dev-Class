using DevClass.Application.Features.Auth.Commands.RefreshToken;
using DevClass.Application.Shared;
using DevClass.Domain.Interfaces;
using MediatR;

namespace DevClass.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResult>>
{
    private readonly ITokenService _tokenService;

    public RefreshTokenHandler(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task<Result<RefreshTokenResult>> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        try
        {
            var newAccessToken = await _tokenService.RefreshTokenAsync(request.RefreshToken);
            
            return Result<RefreshTokenResult>.Success(new RefreshTokenResult
            {
                AccessToken = newAccessToken,
                RefreshToken = request.RefreshToken
            });
        }
        catch (Exception ex) when (ex.Message.Contains("Invalid or expired"))
        {
            return Result<RefreshTokenResult>.Failure(new Error("INVALID_REFRESH_TOKEN", "Invalid or expired refresh token"));
        }
    }
}