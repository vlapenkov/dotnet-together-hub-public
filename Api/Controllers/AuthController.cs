using Application.Security.Commands.Register;
using Application.Security.Dto;
using Application.Security.Queries.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Логин юзера
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(IdentityUserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LoginQuery(dto), cancellationToken);
        return Ok(new { result = result.Response });
    }

    /// <summary>
    /// Регистрация юзера
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(IdentityUserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterUserRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RegisterCommand(dto), cancellationToken);
        return Ok(new { result = result.Response });
    }
}
