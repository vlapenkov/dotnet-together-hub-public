using Application.Topics.Dtos;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Commands.CreateTopic;

public record CreateTopicCommand(CreateTopicDto TopicDto)
    : ICommand<CreateTopicResult>;

public record CreateTopicResult(TopicResponseDto TopicResponseDto);
