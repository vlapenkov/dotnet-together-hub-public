using Domain.Abstractions;
using Domain.Enums;
using Domain.Security;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models;
public class Relationship : Entity<RelationshipId>
{
    public required TopicId TopicReference { get; set; }
    public required Topic CurrentTopic { get; set; }

    public required string UserReference { get; set; }
    public required CustomIdentityUser CurrentUser { get; set; }

    public ParticipantRole Role { get; set; }



    public static Relationship Create(RelationshipId id,
        string userId, CustomIdentityUser user,
        ParticipantRole role, TopicId topicReference, Topic topic)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId, nameof(userId));

        return new Relationship { Id = id, TopicReference = topicReference, CurrentTopic = topic, CurrentUser = user, UserReference = userId, Role = role };

    }
}
