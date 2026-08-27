using Zeno.Abstractions;
using Zeno.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddZeno(typeof(Program).Assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/users", async (string username, IMediator mediator, CancellationToken cancellationToken) =>
{
 
    var response = await mediator.Send(new CreateUserCommand(username), cancellationToken);
    
    return Results.Created($"/users/{response}", new { Id = response, Username = username });
})
.WithName("CreateUser")
.WithSummary("Creates a new user via Zeno Request");

app.MapPost("/notifications", async (string message, IMediator mediator, CancellationToken cancellationToken) =>
{
    await mediator.Publish(new SystemAlertEvent(message), cancellationToken);
    
    return Results.Accepted();
})
.WithName("PublishNotification")
.WithSummary("Publishes a system alert via Zeno Notification");

app.Run();

public record CreateUserCommand(string Username) : IRequest<string>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, string>
{
    public async Task<string> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Simulate long-running database insertion that can be cancelled
        await Task.Delay(3000, cancellationToken);
        
        var newId = Guid.NewGuid().ToString("N")[..8];
        return newId;
    }
}

public record SystemAlertEvent(string Message) : INotification;

public class EmailAlertHandler : INotificationHandler<SystemAlertEvent>
{
    public async Task Handle(SystemAlertEvent notification, CancellationToken cancellationToken)
    {
        // Simulate long-running email dispatch
        await Task.Delay(1000, cancellationToken);
        Console.WriteLine($"[Email System] ALERT: {notification.Message}");
    }
}

public class LogAlertHandler : INotificationHandler<SystemAlertEvent>
{
    public Task Handle(SystemAlertEvent notification, CancellationToken cancellationToken)
    {
        // Simulate logging the alert to a structured logging system
        Console.WriteLine($"[Logging System] Recorded alert: {notification.Message}");
        return Task.CompletedTask;
    }
}
