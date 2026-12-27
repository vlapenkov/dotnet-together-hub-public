using Application.Security.Commands.Login;
using Application.Security.Commands.Register;
using Application.Security.Dto;
using Application.Security.Services;
using Domain.Security;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthController(IMediator mediator)
    : ControllerBase
{
    [HttpPost("login")]
    public async Task<IResult> Login(LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LoginCommand(dto), cancellationToken);
        return Results.Ok(new { result = result.Response });
    }

    [HttpPost("register")]
    public async Task<IResult> Register(RegisterUserRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RegisterCommand(dto), cancellationToken);
        return Results.Ok(new { result = result.Response });
    }
}
