using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.CQRS;
using MediatR;



public interface IQuery<out TResponse>
    : IRequest<TResponse>
{
}
