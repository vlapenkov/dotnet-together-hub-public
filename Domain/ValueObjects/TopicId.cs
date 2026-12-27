using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public record TopicId
    {
        public Guid Value { get; }

        public TopicId(Guid value)
        {
            this.Value = value;
        }

        public static TopicId Of(Guid value)
        {
            if (value == Guid.Empty)
            { throw new DomainException("Topic Id пустой"); }
            return new TopicId(value);
        }
    }
}
