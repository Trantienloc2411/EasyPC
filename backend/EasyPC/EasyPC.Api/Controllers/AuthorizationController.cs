using AuthorizationModule.Application.Commands.Login;
using AuthorizationModule.Application.DTOs;
using MediatR;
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
        
        if (!response.IsSuccess)
        {
            
            var status = response.ErrorType == ErrorType.Unauthorized
                ? StatusCodes.Status401Unauthorized
                : StatusCodes.Status400BadRequest;
            return Problem(title: response.Errors.FirstOrDefault(), statusCode: status,
                extensions: new Dictionary<string, object?> { ["errors"] = response.Errors });
        }
        return Ok(response.Value);
    }
}