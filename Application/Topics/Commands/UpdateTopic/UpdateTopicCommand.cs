using Application.Topics.Dtos;
using Shared.CQRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Topics.Commands.UpdateTopic;
public record UpdateTopicCommand(Guid Id, UpdateTopicDto UpdateTopicDto)
    : ICommand<UpdateTopicResult>;

public record UpdateTopicResult(TopicResponseDto Result);
