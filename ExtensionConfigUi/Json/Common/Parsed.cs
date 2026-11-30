namespace ExtensionConfigUi.Json.Common;

/// <summary>A value of a token, or the reason why the token is not one.</summary>
internal readonly struct Parsed<T>
{
    private Parsed(T value, string? problem)
    {
        Value = value;
        Problem = problem;
    }

    public T Value { get; }

    public string? Problem { get; }

    public static Parsed<T> Ok(T value) => new(value, null);

    public static Parsed<T> Bad(string problem) => new(default!, problem);
}
