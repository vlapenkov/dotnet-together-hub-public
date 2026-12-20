using Application.Topics.Dtos;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Queries.GetTopics;
public class GetTopicsHandler(IApplicationDbContext dbContext) : IQueryHandler<GetTopicsQuery, GetTopicsResult>
{
    public async Task<GetTopicsResult> Handle(GetTopicsQuery request, CancellationToken cancellationToken)
    {
        var topics = await dbContext.Topics.Where(p => !p.IsDeleted).ToListAsync(cancellationToken);

        var res = topics.Select(p => new TopicResponseDto(p.Id.Value, p.Title, p.Summary, p.TopicType, new LocationDto(p.Location.City, p.Location.Street), p.EventStart)).ToList();


        return new GetTopicsResult(res);
    }
}
