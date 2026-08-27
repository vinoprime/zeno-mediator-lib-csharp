using Zeno.Abstractions;
using Zeno.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Zeno.Tests;

public class MediatorTests
{
    // 1. Request test classes
    public record Ping(string Message) : IRequest<string>;
    
    public class PingHandler : IRequestHandler<Ping, string>
    {
        public Task<string> Handle(Ping request, CancellationToken cancellationToken)
        {
            return Task.FromResult(request.Message + " Pong");
        }
    }

    // 2. Notification test classes
    public record UserCreated(string Username) : INotification;

    public class EmailService : INotificationHandler<UserCreated>
    {
        public static bool Invoked { get; set; }
        public Task Handle(UserCreated notification, CancellationToken cancellationToken)
        {
            Invoked = true;
            return Task.CompletedTask;
        }
    }

    public class LoggingService : INotificationHandler<UserCreated>
    {
        public static bool Invoked { get; set; }
        public Task Handle(UserCreated notification, CancellationToken cancellationToken)
        {
            Invoked = true;
            return Task.CompletedTask;
        }
    }

    // 3. Pipeline behavior test classes
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        public static bool Invoked { get; set; }
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            Invoked = true;
            var response = await next(cancellationToken);
            return response;
        }
    }

    [Fact]
    public async Task Send_Should_Route_To_Correct_Handler_And_Return_Result()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddZeno(typeof(MediatorTests).Assembly);
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var response = await mediator.Send(new Ping("Ping"));

        // Assert
        Assert.Equal("Ping Pong", response);
    }

    [Fact]
    public async Task Publish_Should_Invoke_All_Handlers()
    {
        // Arrange
        EmailService.Invoked = false;
        LoggingService.Invoked = false;
        
        var services = new ServiceCollection();
        services.AddZeno(typeof(MediatorTests).Assembly);
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Publish(new UserCreated("Alice"));

        // Assert
        Assert.True(EmailService.Invoked);
        Assert.True(LoggingService.Invoked);
    }

    [Fact]
    public async Task Send_Should_Execute_Pipeline_Behaviors()
    {
        // Arrange
        LoggingBehavior<Ping, string>.Invoked = false;

        var services = new ServiceCollection();
        services.AddZeno(typeof(MediatorTests).Assembly);
        // Behaviors need to be registered in order if multiple exist, the extension scans them but order isn't guaranteed. 
        // For testing, just having it registered is enough to check if it's hit.
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var response = await mediator.Send(new Ping("Ping"));

        // Assert
        Assert.True(LoggingBehavior<Ping, string>.Invoked);
        Assert.Equal("Ping Pong", response);
    }
}
