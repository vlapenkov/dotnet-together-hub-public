using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Domain.Security;
public class CustomIdentityUser : IdentityUser
{
    public required string FullName { get; set; }
    public required string About { get; set; }

    public List<Relationship> Topics { get; set; } = new();
}
