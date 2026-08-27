namespace Zeno.Abstractions;

/// <summary>
/// Represents a behavior in the request pipeline.
/// </summary>
/// <typeparam name="TRequest">The type of the request.</typeparam>
/// <typeparam name="TResponse">The type of the response.</typeparam>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Handles the request in the pipeline, typically invoking the next delegate.
    /// </summary>
    /// <param name="request">The request object.</param>
    /// <param name="next">The delegate to call the next behavior or the handler itself.</param>
    /// <param name="cancellationToken">An optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing the response.</returns>
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}

/// <summary>
/// Delegate representing the continuation of the pipeline execution.
/// </summary>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <returns>A task representing the asynchronous operation, containing the response.</returns>
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>(CancellationToken cancellationToken);
