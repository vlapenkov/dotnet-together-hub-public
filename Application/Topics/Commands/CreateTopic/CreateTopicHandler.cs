namespace Application.Topics.Commands.CreateTopic;

using Domain.Models;
using Domain.ValueObjects;
using global::Application.Topics.Commands.CreateTopic;
using global::Application.Topics.Dtos;
using Shared.CQRS;



public class CreateTopicHandler(IApplicationDbContext dbContext)
    : ICommandHandler<CreateTopicCommand, CreateTopicResult>
{
    public async Task<CreateTopicResult> Handle(CreateTopicCommand request,
        CancellationToken cancellationToken)
    {
        var topic = CreateTopic(request.TopicDto);
        dbContext.Topics.Add(topic);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new TopicResponseDto(topic.Id.Value, topic.Title, topic.Summary, topic.TopicType, new LocationDto(topic.Location.City, topic.Location.Street), topic.EventStart);

        return new CreateTopicResult(response);
    }

    private Topic CreateTopic(CreateTopicDto dto)
    {
        return Topic.Create(
            TopicId.Of(Guid.NewGuid()),
            dto.Title,
            dto.EventStart,
            dto.Summary,
            dto.TopicType,
            Location.Of(dto.Location.City, dto.Location.Street)
        );
    }
}
