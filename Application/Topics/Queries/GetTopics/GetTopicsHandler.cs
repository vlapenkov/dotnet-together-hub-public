using Application.Topics.Dtos;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Queries.GetTopics;
public class GetTopicsHandler(IApplicationDbContext dbContext, IMapper mapper)
    : IQueryHandler<GetTopicsQuery, GetTopicsResult>
{
    public async Task<GetTopicsResult> Handle(GetTopicsQuery request,
        CancellationToken cancellationToken)
    {
        var topics = await dbContext.Topics
            .Where(p => !p.IsDeleted)
            .ToListAsync(cancellationToken);

        var res = mapper.Map<List<TopicResponseDto>>(topics);

        return new GetTopicsResult(res);
    }
}