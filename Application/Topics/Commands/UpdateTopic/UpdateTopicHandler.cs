using Application.Topics.Dtos;
using Domain.Exceptions;
using Domain.ValueObjects;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Commands.UpdateTopic;
public class UpdateTopicHandler(IApplicationDbContext dbContext)
    : ICommandHandler<UpdateTopicCommand, UpdateTopicResult>
{
    public async Task<UpdateTopicResult> Handle(UpdateTopicCommand request,
     CancellationToken cancellationToken)
    {
        TopicId topicId = TopicId.Of(request.Id);

        var topic = await dbContext.Topics.FindAsync([topicId], cancellationToken);

        if (topic is null || topic.IsDeleted)
        {
            throw new TopicNotFoundException(request.Id);
        }

        var dto = request.UpdateTopicDto;
        topic.Update(dto.Title, dto.Summary, dto.TopicType, dto.EventStart, Location.Of(
            dto.Location.City,
            dto.Location.Street
        ));


        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateTopicResult(new TopicResponseDto(topic.Id.Value, topic.Title, topic.Summary,topic.TopicType, new LocationDto(topic.Location.City, topic.Location.Street), topic.EventStart));
    }
}


