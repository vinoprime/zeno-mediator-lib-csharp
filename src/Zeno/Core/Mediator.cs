using System.Collections.Concurrent;
using Zeno.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Zeno.Core;

/// <summary>
/// The default implementation of the mediator pattern.
/// Uses the provided <see cref="IServiceProvider"/> to resolve handlers and behaviors dynamically.
/// </summary>
public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;
    
    // Caches for the wrappers to avoid reflection overhead on subsequent calls for the same types
    private static readonly ConcurrentDictionary<Type, object> _requestHandlers = new();
    private static readonly ConcurrentDictionary<Type, NotificationHandlerWrapper> _notificationHandlers = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="Mediator"/> class using primary constructors.
    /// </summary>
    /// <param name="serviceProvider">The service provider to resolve dependencies.</param>
    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    /// <inheritdoc />
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();

        // Get or create the strongly-typed wrapper for this specific request type
        var handler = (RequestHandlerWrapper<TResponse>)_requestHandlers.GetOrAdd(requestType,
            static t =>
            {
                // Reflection is used only once per request type to create the wrapper
                var wrapperType = typeof(RequestHandlerWrapperImpl<,>).MakeGenericType(t, typeof(TResponse));
                return Activator.CreateInstance(wrapperType) 
                    ?? throw new InvalidOperationException($"Could not create wrapper for {t}");
            });

        // Dispatch through the typed wrapper
        return handler.Handle(request, _serviceProvider, cancellationToken);
    }

    /// <inheritdoc />
    public Task Publish(object notification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(notification);

        var notificationType = notification.GetType();

        // Ensure the provided object implements INotification
        if (notification is not INotification typedNotification)
        {
            throw new ArgumentException($"{nameof(notification)} does not implement {nameof(INotification)}");
        }

        // Get or create the strongly-typed wrapper for this specific notification type
        var handler = _notificationHandlers.GetOrAdd(notificationType,
            static t =>
            {
                // Reflection is used only once per notification type to create the wrapper
                var wrapperType = typeof(NotificationHandlerWrapperImpl<>).MakeGenericType(t);
                return (NotificationHandlerWrapper)(Activator.CreateInstance(wrapperType)
                    ?? throw new InvalidOperationException($"Could not create wrapper for {t}"));
            });

        // Dispatch through the typed wrapper
        return handler.Handle(typedNotification, _serviceProvider, cancellationToken);
    }

    /// <inheritdoc />
    public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        return Publish((object)notification, cancellationToken);
    }
}
