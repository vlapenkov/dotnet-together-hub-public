namespace Application.Topics.Commands.CreateTopic;

using Application.Security.Services;
using AutoMapper;
using Domain.Enums;
using Domain.Models;
using Domain.ValueObjects;
using global::Application.Topics.Dtos;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;



public class CreateTopicHandler(IApplicationDbContext dbContext, IMapper mapper, IUserAccessor userAccessor)
    : ICommandHandler<CreateTopicCommand, CreateTopicResult>
{
    public async Task<CreateTopicResult> Handle(CreateTopicCommand request,
        CancellationToken cancellationToken)
    {

        var user = await dbContext.Users.FirstOrDefaultAsync(user => user.UserName == userAccessor.GetUsername());

        var newTopic = mapper.Map<Topic>(request.TopicDto);


        var relationship = Relationship.Create(
            id: RelationshipId.Of(Guid.NewGuid()),
            userId: user!.Id,
            user: user,
            role: ParticipantRole.Organizer,
            newTopic.Id,
            topic: newTopic
        );

        newTopic.Users.Add(relationship);

        dbContext.Topics.Add(newTopic);
        await dbContext.SaveChangesAsync(cancellationToken);

        TopicResponseDto response;


        try
        {
            response = mapper.Map<TopicResponseDto>(newTopic);
        }
        catch (AutoMapperMappingException ex)
        {
            var inner = ex.InnerException;
            var msg = inner?.Message ?? "no inner";
            var stack = inner?.StackTrace ?? ex.StackTrace;
            throw new Exception($"AM inner: {msg}\n{stack}", ex);
        }

        return new CreateTopicResult(response);
    }
}
