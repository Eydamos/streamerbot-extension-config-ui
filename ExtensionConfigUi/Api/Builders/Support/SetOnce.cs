namespace ExtensionConfigUi.Api.Builders.Support;

/// <summary>Remembers how often a setter of a builder was called, so Build() can report a value that was set twice.</summary>
internal abstract class SetOnceBase
{
    protected SetOnceBase(string name)
    {
        Name = name;
    }

    /// <summary>The name of the setter, as the author wrote it.</summary>
    public string Name { get; }

    /// <summary>How often the setter was called.</summary>
    public int Count { get; protected set; }

    public bool HasValue => Count > 0;
}

/// <summary>A value that should be set at most once. A second call is recorded and the last value is kept.</summary>
internal sealed class SetOnce<T> : SetOnceBase
{
    public SetOnce(string name)
        : base(name) { }

    public T? Value { get; private set; }

    public void Set(T value)
    {
        Value = value;
        Count++;
    }
}

internal static class SetOnceExtensions
{
    /// <summary>The value if the setter was called, otherwise <c>null</c>.</summary>
    public static T? ValueOrNull<T>(this SetOnce<T> setOnce)
        where T : struct => setOnce.HasValue ? setOnce.Value : null;
}
