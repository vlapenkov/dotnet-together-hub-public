using Application.Exceptions;
using Application.Security.Services;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;

namespace Application.Topics.Commands.DeleteTopic;

public class DeleteTopicHandler(IApplicationDbContext dbContext, IUserAccessor userAccessor)
    : ICommandHandler<DeleteTopicCommand, DeleteTopicResult>
{
    public async Task<DeleteTopicResult> Handle(DeleteTopicCommand request,
        CancellationToken cancellationToken)
    {
        TopicId topicId = TopicId.Of(request.TopicId);

        var topic = await dbContext.Topics.FindAsync([topicId], cancellationToken);

        if (topic is null || topic.IsDeleted)
        {
            throw new TopicNotFoundException(request.TopicId);
        }

        var userName = userAccessor.GetUsername();

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == userName);

        if (user is null)
        {
            throw new UserNotFoundException(userName);
        }

        string organizerUsername = topic.Users
            .FirstOrDefault(u => u.Role == ParticipantRole.Organizer)?
            .CurrentUser?.UserName;

        if (organizerUsername != userName)
        {
            throw new UserNotOrganizerException(userName, topic.Id.Value);
        }

        topic.IsDeleted = true;
        topic.DeletedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteTopicResult(true);
    }
}
