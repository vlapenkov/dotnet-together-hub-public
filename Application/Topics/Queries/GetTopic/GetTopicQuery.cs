using Application.Topics.Dtos;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Queries.GetTopics;
public record GetTopicQuery(Guid id) : IQuery<GetTopicResult>
{
}

public record GetTopicResult(TopicResponseDto Topic);
