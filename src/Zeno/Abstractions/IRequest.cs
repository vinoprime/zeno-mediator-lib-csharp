namespace Zeno.Abstractions;

/// <summary>
/// Defines a marker interface to represent a request with a void response.
/// </summary>
public interface IRequest : IRequest<Unit>
{
}

/// <summary>
/// Defines a marker interface to represent a request with a specific response type.
/// </summary>
/// <typeparam name="TResponse">The type of the response.</typeparam>
public interface IRequest<out TResponse>
{
}

/// <summary>
/// Represents a void type, since void is not a valid return type in generic interfaces.
/// </summary>
public readonly struct Unit : IEquatable<Unit>
{
    public static readonly Unit Value = new();

    public bool Equals(Unit other) => true;
    public override bool Equals(object? obj) => obj is Unit;
    public override int GetHashCode() => 0;
    public static bool operator ==(Unit left, Unit right) => true;
    public static bool operator !=(Unit left, Unit right) => false;
}
