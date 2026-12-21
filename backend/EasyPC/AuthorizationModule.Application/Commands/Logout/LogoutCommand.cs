using AuthorizationModule.Application.DTOs;
using MediatR;

namespace AuthorizationModule.Application.Commands.Logout;

public record LogoutCommand (string RefreshToken, string IpAddress)
    : IRequest;
