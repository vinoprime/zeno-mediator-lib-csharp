using Zeno.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Zeno.Core;

/// <summary>
/// A non-generic base class that allows dynamic dispatching of requests to strongly typed generic handlers.
/// </summary>
/// <typeparam name="TResponse">The type of the response.</typeparam>
internal abstract class RequestHandlerWrapper<TResponse>
{
    /// <summary>
    /// Handles the request dynamically.
    /// </summary>
    /// <param name="request">The request object.</param>
    /// <param name="serviceProvider">The service provider to resolve dependencies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation, containing the response.</returns>
    public abstract Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

/// <summary>
/// The strongly typed implementation of the request wrapper.
/// </summary>
/// <typeparam name="TRequest">The type of the request.</typeparam>
/// <typeparam name="TResponse">The type of the response.</typeparam>
internal class RequestHandlerWrapperImpl<TRequest, TResponse> : RequestHandlerWrapper<TResponse>
    where TRequest : IRequest<TResponse>
{
    public override Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        // Resolve the specific handler and behaviors from the service provider
        var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
        var behaviors = serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();

        // Start building the pipeline from the core handler outwards
        RequestHandlerDelegate<TResponse> next = (ct) => handler.Handle((TRequest)request, ct);

        // Chain the behaviors (reverse order ensures they run outside-in)
        foreach (var behavior in behaviors.Reverse())
        {
            var capturedNext = next;
            next = (ct) => behavior.Handle((TRequest)request, capturedNext, ct);
        }

        // Execute the assembled pipeline
        return next(cancellationToken);
    }
}
