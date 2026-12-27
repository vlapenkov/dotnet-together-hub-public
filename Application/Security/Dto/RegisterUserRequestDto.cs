namespace Application.Security.Dto;
public record RegisterUserRequestDto(
    string FullName,
    string Username,
    string Email,
    string Password
);
