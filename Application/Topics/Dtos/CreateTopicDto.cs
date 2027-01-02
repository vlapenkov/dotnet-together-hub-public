using Domain.Models;

namespace Application.Topics.Dtos;
public record CreateTopicDto(
    string Title,
    string Summary,
    string TopicType,
    LocationDto Location,
    DateTime EventStart
    
);
