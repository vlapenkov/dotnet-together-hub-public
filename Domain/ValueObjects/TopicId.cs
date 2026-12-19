using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
