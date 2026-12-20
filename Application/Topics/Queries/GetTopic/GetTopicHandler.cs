using Application.Topics.Dtos;
using Application.Topics.Queries.GetTopics;
using Domain.Exceptions;
using Domain.Models;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Queries.GetTopic;
public class GetTopicHandler(IApplicationDbContext dbContext) : IQueryHandler<GetTopicQuery, GetTopicResult>
{
    public async Task<GetTopicResult> Handle(GetTopicQuery request, CancellationToken cancellationToken)
    {
        var topicId = TopicId.Of(request.id);

        Topic topic = await dbContext.Topics.Where(p => !p.IsDeleted).FirstOrDefaultAsync(x => x.Id == topicId, cancellationToken) ?? throw new DomainException($"Сущность с id={request.id} не найдена");


        var response = new TopicResponseDto(topic.Id.Value, topic.Title, topic.Summary, topic.TopicType, new LocationDto(topic.Location.City, topic.Location.Street), topic.EventStart);

        return new GetTopicResult(response);
    }
}
