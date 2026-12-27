using Application.Topics.Dtos;
using Shared.CQRS;

namespace Application.Topics.Commands.CreateTopic;

public record CreateTopicCommand(CreateTopicDto TopicDto)
    : ICommand<CreateTopicResult>;

public record CreateTopicResult(TopicResponseDto TopicResponseDto);
