using Application.Exceptions;
using Application.Security.Services;
using Application.Topics.Dtos;
using AutoMapper;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;


namespace Application.Topics.Commands.UpdateTopic;
public class UpdateTopicHandler(IApplicationDbContext dbContext, IMapper mapper, IUserAccessor userAccessor)
    : ICommandHandler<UpdateTopicCommand, UpdateTopicResult>
{
    public async Task<UpdateTopicResult> Handle(UpdateTopicCommand request,
        CancellationToken cancellationToken)
    {
        TopicId topicId = TopicId.Of(request.Id);

        var topic = await dbContext.Topics
     .Include(t => t.Users)
         .ThenInclude(r => r.CurrentUser)
     .FirstOrDefaultAsync(t => t.Id == topicId, cancellationToken);


        if (topic is null || topic.IsDeleted)
        {
            throw new TopicNotFoundException(request.Id);
        }

        var dto = request.UpdateTopicDto;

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
        mapper.Map(dto, topic);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateTopicResult(mapper.Map<TopicResponseDto>(topic));
    }
}


