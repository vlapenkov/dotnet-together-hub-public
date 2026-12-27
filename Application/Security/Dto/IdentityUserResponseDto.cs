using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dto;
public record IdentityUserResponseDto(
    string Username,
    string Email,
    string JwtToken
);