using AuthorizationModule.Application.DTOs;
using AuthorizationModule.Application.Interfaces;
using FluentValidation;
using MediatR;
using Shared.Application.Common;

namespace AuthorizationModule.Application.Commands.Login;

public class LoginCommandHandler(IAuthService authService, IValidator<LoginCommand> validator)
    : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request,ct);
        if (!validationResult.IsValid) return Result<AuthResponseDto>.Failure([
            .. validationResult.Errors.Select(x => x.ErrorMessage)
        ]);
        return await authService.LoginAsync(request.UserName, request.Password, request.IpAddress, ct);
    }
}