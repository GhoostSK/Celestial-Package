using Celestial.SharedKernel.Common;
using Celestial.SharedKernel.Domain;
using MediatR;

namespace Celestial.SharedKernel.Mediator;

/// <summary>
///     Base handler for all MediatR requests.
///     Implements a unified pattern for CQRS handlers.
/// </summary>
public abstract class BaseRequestHandler<TRequest, TResult> : IRequestHandler<TRequest, TResult>
    where TRequest : BaseEntity, IRequest<TResult>
    where TResult : ServiceResContextBase, new()
{
    public async Task<TResult> Handle(TRequest request, CancellationToken cancellationToken)
    {
        return await HandleCore(request, cancellationToken);
    }

    protected abstract Task<TResult> HandleCore(TRequest request, CancellationToken cancellationToken);

    protected TResult Failure(ValidationError error)
    {
        var result = new TResult();
        result.Failure(error);
        return result;
    }

    protected TResult Failure(string code, string message)
    {
        var result = new TResult();
        result.Failure(code, message);
        return result;
    }
}