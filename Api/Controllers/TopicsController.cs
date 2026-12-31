using Application.Topics.Commands.CreateTopic;
using Application.Topics.Commands.DeleteTopic;
using Application.Topics.Commands.UpdateTopic;
using Application.Topics.Dtos;
using Application.Topics.Queries.GetTopics;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TopicsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Получение списка топиков
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TopicResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TopicResponseDto>>> GetTopics(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTopicsQuery(), cancellationToken);
        return Ok(result.Topics);
    }

    /// <summary>
    /// Получение топика по идентификатору
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TopicResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TopicResponseDto>> GetTopic(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTopicQuery(id), cancellationToken);
        return Ok(result.Topic);
    }

    /// <summary>
    /// Создание топика
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TopicResponseDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<TopicResponseDto>> CreateTopic(
        CreateTopicDto dto,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateTopicCommand(dto), cancellationToken);
        var topic = result.TopicResponseDto;

        return CreatedAtAction(nameof(GetTopic), new { id = topic.Id }, topic);
    }

    /// <summary>
    /// Обновление топика
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TopicResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TopicResponseDto>> UpdateTopic(
        Guid id,
        UpdateTopicDto dto,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateTopicCommand(id, dto), cancellationToken);
        return Ok(result.Result);
    }

    /// <summary>
    /// Удаление топика
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTopic(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTopicCommand(id), cancellationToken);
        return NoContent();
    }
}
