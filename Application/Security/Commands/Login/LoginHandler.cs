using Application.Security.Dto;
using Application.Security.Services;
using Domain.Exceptions;
using Domain.Security;
using Microsoft.AspNetCore.Identity;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Commands.Login;
public class LoginHandler(
    UserManager<CustomIdentityUser> manager,
    IJwtSecurityService securityService)
    : ICommandHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var user = await manager.FindByEmailAsync(dto.Email);

        if (user is null)
        {
            throw new UnauthorizedException("Неверный email или пароль");
        }

        var isValidPassword = await manager.CheckPasswordAsync(user, dto.Password);

        if (!isValidPassword)
        {
            throw new UnauthorizedException("Неверный email или пароль");
        }

        var response = new IdentityUserResponseDto(
            user.UserName!, user.Email!, securityService.CreateToken(user)
        );

        return new LoginResult(response);
    }
}