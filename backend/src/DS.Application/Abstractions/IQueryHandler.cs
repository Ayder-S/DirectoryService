using CSharpFunctionalExtensions;
using Shared.Kernel.AppFails;

namespace DS.Application.Abstractions;

public interface IQuery<TResponse>;

public interface IQueryHandler<TResponse, in TQuery>
   where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse, ErrorsList>> Handle(TQuery request, CancellationToken cancellationToken);
}