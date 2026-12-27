using Application.Security.Dto;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Commands.Register;

public record RegisterCommand(RegisterUserRequestDto Dto) : ICommand<RegisterResult>;

public record RegisterResult(IdentityUserResponseDto Response);