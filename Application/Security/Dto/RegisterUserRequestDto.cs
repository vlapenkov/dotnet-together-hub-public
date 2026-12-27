using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Dto;
public record RegisterUserRequestDto(
    string FullName,
    string Username,
    string Email,
    string Password
);
