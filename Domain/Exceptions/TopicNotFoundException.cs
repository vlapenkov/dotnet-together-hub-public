using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions;
public class TopicNotFoundException : DomainException
{
    public TopicNotFoundException(Guid id)
        : base($"Topic with Id '{id}' was not found.")
    {
    }
}
