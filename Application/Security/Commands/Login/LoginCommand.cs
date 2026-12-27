using Application.Security.Dto;
using Shared.CQRS;

namespace Application.Security.Commands.Login;
public record LoginCommand(LoginRequestDto Dto) : ICommand<LoginResult>;

public record LoginResult(IdentityUserResponseDto Response);

