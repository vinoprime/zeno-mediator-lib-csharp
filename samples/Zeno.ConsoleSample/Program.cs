using Zeno.Abstractions;
using Zeno.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddZeno(typeof(Program).Assembly);

var provider = services.BuildServiceProvider();

var mediator = provider.GetRequiredService<IMediator>();

Console.WriteLine("=== Dispatching Request ===");
using var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(1)); 

try
{
    var result = await mediator.Send(new CreateUserCommand("Alice"), cts.Token);
    Console.WriteLine($"Result: {result}");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request was cancelled gracefully!");
}

Console.WriteLine("\n=== Publishing Notification ===");

await mediator.Publish(new UserCreatedEvent("Alice"), CancellationToken.None);

Console.WriteLine("\nDone!");

public record CreateUserCommand(string Username) : IRequest<string>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, string>
{
    public async Task<string> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Handler] Creating user: {request.Username}");
        
        // Simulate a long running task to demonstrate cancellation
        await Task.Delay(3000, cancellationToken);
        
        return $"User_{request.Username}_123";
    }
}

public record UserCreatedEvent(string Username) : INotification;

public class EmailHandler : INotificationHandler<UserCreatedEvent>
{
    public Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[EmailHandler] Sending welcome email to {notification.Username}");
        return Task.CompletedTask;
    }
}

public class LoggingHandler : INotificationHandler<UserCreatedEvent>
{
    public Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[LoggingHandler] User {notification.Username} was created successfully.");
        return Task.CompletedTask;
    }
}

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[Behavior] Intercepted Request: {typeof(TRequest).Name}");
        
        var response = await next(cancellationToken);
        
        Console.WriteLine($"[Behavior] Response from {typeof(TRequest).Name}: {response}");
        
        return response;
    }
}
