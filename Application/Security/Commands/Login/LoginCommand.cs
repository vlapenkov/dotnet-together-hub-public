using Application.Security.Dto;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Commands.Login;
public record LoginCommand(LoginRequestDto Dto) : ICommand<LoginResult>;

public record LoginResult(IdentityUserResponseDto Response);

