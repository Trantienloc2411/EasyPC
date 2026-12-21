using AuthorizationModule.Application.DTOs;
using MediatR;
using Shared.Application.Common;

namespace AuthorizationModule.Application.Commands.Refresh;

public record RefreshCommand(string RefreshToken, string IpAddress) : IRequest<Result<AuthResponseDto>>;
