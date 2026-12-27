namespace Application.Topics.Commands.CreateTopic;

using AutoMapper;
using Domain.Models;
using Domain.ValueObjects;
using global::Application.Topics.Commands.CreateTopic;
using global::Application.Topics.Dtos;
using Shared.CQRS;



public class CreateTopicHandler(IApplicationDbContext dbContext, IMapper mapper)
    : ICommandHandler<CreateTopicCommand, CreateTopicResult>
{
    public async Task<CreateTopicResult> Handle(CreateTopicCommand request,
        CancellationToken cancellationToken)
    {
        var topic = mapper.Map<Topic>(request.TopicDto);

        dbContext.Topics.Add(topic);
        await dbContext.SaveChangesAsync(cancellationToken);

        TopicResponseDto response;


        response = mapper.Map<TopicResponseDto>(topic);



        return new CreateTopicResult(response);
    }
}
