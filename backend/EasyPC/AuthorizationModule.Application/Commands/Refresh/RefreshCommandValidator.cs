using FluentValidation;

namespace AuthorizationModule.Application.Commands.Refresh;

public class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token is required");
        RuleFor(x => x.RefreshToken).MaximumLength(200).WithMessage("Refresh token is 200 character long");
    }
}