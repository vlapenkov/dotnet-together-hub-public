using Application.Security.Dto;
using Shared.CQRS;

namespace Application.Security.Queries.Login;
public record LoginQuery(LoginRequestDto Dto) : IQuery<LoginResult>;

public record LoginResult(IdentityUserResponseDto Response);

