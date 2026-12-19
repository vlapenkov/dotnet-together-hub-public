
using Application.Topics.Queries.GetTopics;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Topics.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TopicsController(IMediator mediator)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Topic>>> GetTopics()
    {
        return Ok(await mediator.Send (new GetTopicsQuery()));
    }
}
