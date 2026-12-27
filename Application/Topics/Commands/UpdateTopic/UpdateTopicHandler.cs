using Application.Topics.Dtos;
using AutoMapper;
using Domain.Exceptions;
using Domain.ValueObjects;
using Shared.CQRS;


namespace Application.Topics.Commands.UpdateTopic;
public class UpdateTopicHandler(IApplicationDbContext dbContext, IMapper mapper)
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

        // Вариант 1: через доменный метод Update (сохраняет инкапсуляцию и логику ??)
        //var location = mapper.Map<Location>(dto.Location);
        //topic.Update(dto.Title, dto.Summary, dto.TopicType, dto.EventStart, location);

        // Вариант 2 (если хотите полностью через маппер):
         mapper.Map(dto, topic);

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateTopicResult(mapper.Map<TopicResponseDto>(topic));
    }
}


