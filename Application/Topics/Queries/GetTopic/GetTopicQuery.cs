using Application.Topics.Dtos;
using Shared.CQRS;

namespace Application.Topics.Queries.GetTopics;
public record GetTopicQuery(Guid id) : IQuery<GetTopicResult>
{
}

public record GetTopicResult(TopicResponseDto Topic);
