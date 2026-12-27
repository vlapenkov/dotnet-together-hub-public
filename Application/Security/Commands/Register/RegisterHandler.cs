using Application.Security.Dto;
using Application.Security.Services;
using Domain.Exceptions;
using Domain.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Commands.Register;
public class RegisterHandler(
    UserManager<CustomIdentityUser> manager,
    IJwtSecurityService securityService)
    : ICommandHandler<RegisterCommand, RegisterResult>
{
    public async Task<RegisterResult> Handle(RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        if (await manager.Users.AnyAsync(u => u.UserName == dto.Username, cancellationToken))
        {
            throw new DomainException("Username занят");
        }

        if (await manager.Users.AnyAsync(u => u.Email == dto.Email, cancellationToken))
        {
            throw new DomainException("Email занят");
        }

        var user = new CustomIdentityUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserName = dto.Username,
            About = string.Empty
        };

        var result = await manager.CreateAsync(user, dto.Password!);

        if (!result.Succeeded)
        {
            throw new DomainException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        var response = new IdentityUserResponseDto(
            user.UserName!, user.Email!, securityService.CreateToken(user)
        );

        return new RegisterResult(response);
    }
}
