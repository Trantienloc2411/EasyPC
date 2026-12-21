using AuthorizationModule.Application.DTOs;
using AuthorizationModule.Application.Interfaces;
using FluentValidation;
using MediatR;
using Shared.Application.Common;

namespace AuthorizationModule.Application.Commands.Refresh;

public class RefreshCommandHandler (IAuthService service, IValidator<RefreshCommand> validator) : IRequestHandler<RefreshCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request,cancellationToken);
        if (!validationResult.IsValid) return Result<AuthResponseDto>.Failure([
            .. validationResult.Errors.Select(x => x.ErrorMessage)
        ]);
        return await service.RefreshAsync(request.RefreshToken, ipAddress: request.IpAddress, cancellationToken);
        
    }
    
}