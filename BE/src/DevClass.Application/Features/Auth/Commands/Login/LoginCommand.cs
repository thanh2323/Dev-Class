using DevClass.Application.Features.Auth.Commands.Register;
using DevClass.Application.Shared;

namespace DevClass.Application.Features.Auth.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : MediatR.IRequest<Result<AuthResult>>;