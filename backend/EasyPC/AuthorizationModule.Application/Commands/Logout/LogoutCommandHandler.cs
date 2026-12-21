using AuthorizationModule.Application.Interfaces;
using FluentValidation;
using MediatR;

namespace AuthorizationModule.Application.Commands.Logout;

public class LogoutCommandHandler(IAuthService service, IValidator<LogoutCommand> validator) : IRequestHandler<LogoutCommand>
{
    public Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var validationResult =  validator.Validate(request);
        if (!validationResult.IsValid) return Task.CompletedTask;
        return service.LogoutAsync(request.RefreshToken, request.IpAddress, cancellationToken);
    }
}