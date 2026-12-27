namespace Shared.CQRS;
using MediatR;



public interface IQuery<out TResponse>
    : IRequest<TResponse>
{
}
