
namespace Infrastructure.Security.Services;
using Application.Security.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;



public class UserAccessor(IHttpContextAccessor httpContextAccessor) : IUserAccessor
{
    public string GetUsername()
    {
        return httpContextAccessor
            .HttpContext!
            .User
            .FindFirstValue("name")!;
    }
}
