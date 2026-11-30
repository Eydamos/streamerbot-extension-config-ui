using System;

namespace ExtensionConfigUi.Json.Codecs;

/// <summary>
/// One text form of a date or time value in the stored JSON: how to write it, how to read it back and how to describe
/// it in a message. The four forms are in <see cref="ValueFormat"/>.
/// </summary>
internal sealed class TemporalFormat<T>
    where T : struct
{
    public delegate bool TryParseFunc(string? text, out T value);

    private readonly Func<T, string> _format;
    private readonly TryParseFunc _tryParse;

    public TemporalFormat(Func<T, string> format, TryParseFunc tryParse, string expected)
    {
        _format = format;
        _tryParse = tryParse;
        Expected = expected;
    }

    /// <summary>The form in words for a message, for example <c>a time such as 18:30:00</c>.</summary>
    public string Expected { get; }

    public string Format(T value) => _format(value);

    public bool TryParse(string? text, out T value) => _tryParse(text, out value);
}
