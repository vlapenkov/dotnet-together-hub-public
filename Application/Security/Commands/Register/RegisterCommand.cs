using Application.Security.Dto;
using Shared.CQRS;

namespace Application.Security.Commands.Register;

public record RegisterCommand(RegisterUserRequestDto Dto) : ICommand<RegisterResult>;

public record RegisterResult(IdentityUserResponseDto Response);