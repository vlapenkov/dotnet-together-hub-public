namespace Domain.Exceptions;
public class TopicNotFoundException : DomainException
{
    public TopicNotFoundException(Guid id)
        : base($"Topic with Id '{id}' was not found.")
    {
    }
}
