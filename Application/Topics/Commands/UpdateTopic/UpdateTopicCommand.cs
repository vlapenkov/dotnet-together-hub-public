using Application.Topics.Dtos;
using Shared.CQRS;

namespace Application.Topics.Commands.UpdateTopic;
public record UpdateTopicCommand(Guid Id, UpdateTopicDto UpdateTopicDto)
    : ICommand<UpdateTopicResult>;

public record UpdateTopicResult(TopicResponseDto Result);
