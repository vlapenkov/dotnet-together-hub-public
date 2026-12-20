using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.CQRS;

namespace Application.Topics.Commands.DeleteTopic;


public record DeleteTopicCommand(Guid TopicId)
    : ICommand<DeleteTopicResult>;

public record DeleteTopicResult(bool IsSuccess);
