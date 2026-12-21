using AuthorizationModule.Application.Commands.Login;
using AuthorizationModule.Application.Commands.Logout;
using AuthorizationModule.Application.Commands.Refresh;
using AuthorizationModule.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Shared.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EasyPC.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthorizationController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto, CancellationToken ct)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var request = new LoginCommand(loginRequestDto.UserName, loginRequestDto.Password, ipAddress);
        var response = await mediator.Send(request, ct);

        if (response.IsSuccess) return Ok(response.Value);
        var status = response.ErrorType == ErrorType.Unauthorized
            ? StatusCodes.Status401Unauthorized
            : StatusCodes.Status400BadRequest;
        return Problem(title: response.Errors.FirstOrDefault(), statusCode: status,
            extensions: new Dictionary<string, object?> { ["errors"] = response.Errors });
    }

    [HttpPost("logout")]
    [ProducesResponseType(statusCode: StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout([FromBody]RefreshTokenRequestDto requestCommandDto, CancellationToken ct)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var request = new LogoutCommand(requestCommandDto.RefreshToken, ipAddress);
        await mediator.Send(request, ct);
        return NoContent();
    }


    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody]RefreshTokenRequestDto refreshTokenRequestDto, CancellationToken ct)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var request = new RefreshCommand(refreshTokenRequestDto.RefreshToken, ipAddress);
        var response = await mediator.Send(request, ct);
        if(response.IsSuccess) return Ok(response.Value);
        var status = response.ErrorType == ErrorType.Unauthorized
            ? StatusCodes.Status401Unauthorized
            : StatusCodes.Status400BadRequest;
        return Problem(title: response.Errors.FirstOrDefault(), statusCode: status,
            extensions: new Dictionary<string, object?> { ["errors"] = response.Errors });
    }
}