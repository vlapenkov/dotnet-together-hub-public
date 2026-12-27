
using Application.Topics.Commands.CreateTopic;
using Application.Topics.Commands.DeleteTopic;
using Application.Topics.Commands.UpdateTopic;
using Application.Topics.Dtos;
using Application.Topics.Queries.GetTopics;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Topics.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TopicsController(IMediator mediator)
    : ControllerBase
{
    [HttpGet]
    public async Task<IResult> GetTopics()
    {
        return Results.Ok(await mediator.Send(new GetTopicsQuery()));
    }

    [HttpGet("{id}")]
    public async Task<IResult> GetTopic(Guid id)
    {
        return Results.Ok(await mediator.Send(new GetTopicQuery(id)));
    }

    [HttpPost()]
    public async Task<IResult> CreateTopic(CreateTopicDto dto)
    {
        return Results.Ok(await mediator.Send(new CreateTopicCommand(dto)));
    }

    [HttpPut("{id:guid}")]
    public async Task<IResult> UpdateTopic(Guid id, UpdateTopicDto dto)
    {
        return Results.Ok(await mediator.Send(new UpdateTopicCommand(id, dto)));
    }

    [HttpDelete("{id}")]
    public async Task<IResult> DeleteTopic(Guid id)
    {
        return Results.Ok(await mediator.Send(new DeleteTopicCommand(id)));
    }
}
