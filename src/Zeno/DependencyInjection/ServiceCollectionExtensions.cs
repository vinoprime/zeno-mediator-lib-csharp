using System.Reflection;
using Zeno.Abstractions;
using Zeno.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Zeno.DependencyInjection;

/// <summary>
/// Extension methods for setting up mediator services in an <see cref="IServiceCollection" />.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Mediator and scans the specified assemblies for request handlers, notification handlers, and pipeline behaviors.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="assemblies">The assemblies to scan.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddZeno(this IServiceCollection services, params Assembly[] assemblies)
    {
        // Register the core mediator interfaces
        services.TryAddTransient<IMediator, Mediator>();
        services.TryAddTransient<ISender, Mediator>();
        services.TryAddTransient<IPublisher, Mediator>();

        // Scan assemblies for handlers and register them
        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes()
                .Where(t => t is { IsClass: true, IsAbstract: false })
                .ToList();

            foreach (var type in types)
            {
                // Register Request Handlers
                var requestHandlerInterfaces = type.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

                foreach (var handlerInterface in requestHandlerInterfaces)
                {
                    services.AddTransient(type.IsGenericType ? handlerInterface.GetGenericTypeDefinition() : handlerInterface, type);
                }

                // Register Notification Handlers
                var notificationHandlerInterfaces = type.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(INotificationHandler<>));

                foreach (var handlerInterface in notificationHandlerInterfaces)
                {
                    services.AddTransient(type.IsGenericType ? handlerInterface.GetGenericTypeDefinition() : handlerInterface, type);
                }
                
                // Register Pipeline Behaviors
                var behaviorInterfaces = type.GetInterfaces()
                    .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IPipelineBehavior<,>));

                foreach (var behaviorInterface in behaviorInterfaces)
                {
                    services.AddTransient(type.IsGenericType ? behaviorInterface.GetGenericTypeDefinition() : behaviorInterface, type);
                }
            }
        }

        return services;
    }
}
