using DevClass.Application.Features.Auth.Commands.Login;
using DevClass.Application.Features.Auth.Commands.Logout;
using DevClass.Application.Features.Auth.Commands.Register;
using DevClass.Application.Features.Auth.Commands.RefreshToken;
using DevClass.Application.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevClass.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<Result<AuthResult>> Register([FromBody] RegisterCommand command)
        => await _mediator.Send(command);

    [HttpPost("login")]
    public async Task<Result<AuthResult>> Login([FromBody] LoginCommand command)
        => await _mediator.Send(command);

    [HttpPost("refresh")]
    public async Task<Result<RefreshTokenResult>> Refresh([FromBody] RefreshTokenCommand command)
        => await _mediator.Send(command);

    [HttpPost("logout")]
    [Authorize]
    public async Task<Result> Logout([FromBody] LogoutCommand command)
        => await _mediator.Send(command);
}