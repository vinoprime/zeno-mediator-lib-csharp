namespace Zeno.Abstractions;

/// <summary>
/// Combines the capabilities of sending requests and publishing notifications.
/// </summary>
public interface IMediator : ISender, IPublisher
{
}
