namespace Domain.Exceptions;
public class UserNotFoundException : DomainException
{
    public UserNotFoundException(string userName) : base($"Пользователь не найден: {userName}")
    {
    }
}
