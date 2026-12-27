using Application.Topics.Dtos;
using Application.Topics.Queries.GetTopics;
using AutoMapper;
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
public class GetTopicHandler(IApplicationDbContext dbContext, IMapper mapper)
    : IQueryHandler<GetTopicQuery, GetTopicResult>
{
    public async Task<GetTopicResult> Handle(GetTopicQuery request,
        CancellationToken cancellationToken)
    {
        var topicId = TopicId.Of(request.id);

        Topic topic = await dbContext.Topics
            .Where(p => !p.IsDeleted)
            .FirstOrDefaultAsync(x => x.Id == topicId, cancellationToken)
            ?? throw new TopicNotFoundException(request.id);

        var response = mapper.Map<TopicResponseDto>(topic);

        return new GetTopicResult(response);
    }
}
