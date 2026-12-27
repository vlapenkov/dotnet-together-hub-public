using Application.Security.Commands.Login;
using Application.Security.Commands.Register;
using Application.Security.Dto;
using Application.Security.Queries.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthController(IMediator mediator)
    : ControllerBase
{
    /// <summary>
    /// Логин юзера
    /// </summary>    
    [HttpPost("login")]
    public async Task<IResult> Login(LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LoginQuery(dto), cancellationToken);
        return Results.Ok(new { result = result.Response });
    }


    /// <summary>
    /// Регистрация юзера
    /// </summary>    
    [HttpPost("register")]
    public async Task<IResult> Register(RegisterUserRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RegisterCommand(dto), cancellationToken);
        return Results.Ok(new { result = result.Response });
    }
}
