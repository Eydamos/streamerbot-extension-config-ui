namespace System.Diagnostics.CodeAnalysis;

/// <summary>Lets the compiler know that an output is not null when the method returns the given value. net481 has no such attribute.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class NotNullWhenAttribute : Attribute
{
    public NotNullWhenAttribute(bool returnValue)
    {
        ReturnValue = returnValue;
    }

    public bool ReturnValue { get; }
}
