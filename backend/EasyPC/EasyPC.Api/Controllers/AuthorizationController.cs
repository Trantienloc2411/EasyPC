using AuthorizationModule.Application.Commands.Login;
using AuthorizationModule.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Identity.Data;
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
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var request = new LoginCommand(loginRequestDto.UserName, loginRequestDto.Password, ipAddress);
        var response = await mediator.Send(request);
        if (!response.IsSuccess)
        {
            return BadRequest (new ProblemDetails
            {
                Title = response.Errors.FirstOrDefault(),
                Status = StatusCodes.Status400BadRequest,
            });
        }
        return Ok(new AuthResponseDto
        {
            AccessToken = response.Value!.AccessToken,
            RefreshToken = response.Value.RefreshToken,
            UserName = response.Value.UserName,
            AccessTokenExpirationAt =  response.Value.AccessTokenExpirationAt,
            Role = response.Value.Role
        });
    }
}