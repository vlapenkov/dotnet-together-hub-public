namespace Application.Security.Dto;
public record IdentityUserResponseDto(
    string Username,
    string Email,
    string JwtToken
);