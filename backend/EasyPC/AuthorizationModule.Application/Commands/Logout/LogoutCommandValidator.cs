using FluentValidation;

namespace AuthorizationModule.Application.Commands.Logout;

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(command => command.RefreshToken).NotEmpty().WithMessage("Refresh token is required");
        RuleFor(command => command.RefreshToken).MaximumLength(200).WithMessage("Refresh token is 200 character long");
    }
}