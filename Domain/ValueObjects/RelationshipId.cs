using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects;
public record RelationshipId
{
    public Guid Value { get; }
    private RelationshipId(Guid value) => Value = value;

    public static RelationshipId Of(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException("RelationshipId не может быть пустым.");
        }
        return new RelationshipId(value);
    }
}
