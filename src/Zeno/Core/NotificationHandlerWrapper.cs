using Zeno.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Zeno.Core;

/// <summary>
/// A non-generic base class that allows dynamic dispatching of notifications to strongly typed generic handlers.
/// </summary>
internal abstract class NotificationHandlerWrapper
{
    /// <summary>
    /// Handles the notification dynamically.
    /// </summary>
    /// <param name="notification">The notification object.</param>
    /// <param name="serviceProvider">The service provider to resolve dependencies.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public abstract Task Handle(INotification notification, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

/// <summary>
/// The strongly typed implementation of the notification wrapper.
/// </summary>
/// <typeparam name="TNotification">The type of the notification.</typeparam>
internal class NotificationHandlerWrapperImpl<TNotification> : NotificationHandlerWrapper
    where TNotification : INotification
{
    public override Task Handle(INotification notification, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        // Resolve all registered handlers for this specific notification type
        var handlers = serviceProvider.GetServices<INotificationHandler<TNotification>>();

        // Execute all handlers concurrently and await their completion
        // Note: supports only publish strategies  default to parallel using Task.WhenAll.(sequential can be)
        var tasks = handlers.Select(handler => handler.Handle((TNotification)notification, cancellationToken));
        
        return Task.WhenAll(tasks);
    }
}
