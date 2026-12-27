
using Application.Topics.Commands.CreateTopic;
using Application.Topics.Commands.DeleteTopic;
using Application.Topics.Commands.UpdateTopic;
using Application.Topics.Dtos;
using Application.Topics.Queries.GetTopics;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Topics.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TopicsController(IMediator mediator)
    : ControllerBase
{
    /// <summary>
    /// Получение всех топиков
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IResult> GetTopics()
    {
        return Results.Ok(await mediator.Send(new GetTopicsQuery()));
    }

    /// <summary>
    /// Получение топика по id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    public async Task<IResult> GetTopic(Guid id)
    {
        return Results.Ok(await mediator.Send(new GetTopicQuery(id)));
    }

    /// <summary>
    /// Создвание топика
    /// </summary>    
    [HttpPost()]
    public async Task<IResult> CreateTopic(CreateTopicDto dto)
    {
        return Results.Ok(await mediator.Send(new CreateTopicCommand(dto)));
    }

    /// <summary>
    /// Апдейт топика
    /// </summary>    
    [HttpPut("{id:guid}")]
    public async Task<IResult> UpdateTopic(Guid id, UpdateTopicDto dto)
    {
        return Results.Ok(await mediator.Send(new UpdateTopicCommand(id, dto)));
    }

    /// <summary>
    /// Софт-удаление топика
    /// </summary>    
    [HttpDelete("{id}")]
    public async Task<IResult> DeleteTopic(Guid id)
    {
        return Results.Ok(await mediator.Send(new DeleteTopicCommand(id)));
    }
}
