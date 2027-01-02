using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Dtos;
public record UserProfileDto
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = default!;
    public string? Email { get; init; }
    public string Role { get; init; }
}
