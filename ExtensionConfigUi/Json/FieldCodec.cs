using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>What a codec found in a stored token. The reader decides what each case means for the field.</summary>
internal readonly struct FieldRead
{
    private FieldRead(FieldReadKind kind, object? value)
    {
        Kind = kind;
        Value = value;
    }

    public FieldReadKind Kind { get; }

    public object? Value { get; }

    public static FieldRead Of(object value) => new(FieldReadKind.Value, value);

    /// <summary>The token is wrong and a warning says why. The default is used.</summary>
    public static FieldRead Invalid { get; } = new(FieldReadKind.Invalid, null);

    /// <summary>The token holds nothing, like <c>null</c> does.</summary>
    public static FieldRead Empty { get; } = new(FieldReadKind.Empty, null);

    /// <summary>The token holds values, but none of them exists any more.</summary>
    public static FieldRead AllRemoved { get; } = new(FieldReadKind.AllRemoved, null);
}

internal enum FieldReadKind
{
    Value,
    Invalid,
    Empty,
    AllRemoved,
}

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

/// <summary>
/// Everything the JSON formats need to know about one type of field: its default, which CLR type its value has, how a
/// value becomes a token and how a stored token becomes a value (with warnings for what is wrong). The one lookup
/// <see cref="For"/> replaces a switch over the field types in every place that handles values.
/// </summary>
internal abstract class FieldCodec
{
    public static FieldCodec For(FieldNode field) =>
        FieldCodecs.ByFieldType.TryGetValue(field.GetType(), out FieldCodec? codec)
            ? codec
            : throw new ArgumentException("Unknown field type " + field.GetType().Name + ".", nameof(field));

    /// <summary>The default of the field in the type of its value, or <c>null</c> if it has none.</summary>
    public abstract object? DefaultOf(FieldNode field);

    /// <summary>True if the field can be empty. A bool always has a value.</summary>
    public virtual bool AllowsNull => true;

    /// <summary>The value in its stored form. A wrong type is a programming error and throws an <see cref="ArgumentException"/>.</summary>
    public abstract object? Normalize(FieldNode field, object value);

    /// <summary>The token of a value that is not <c>null</c>.</summary>
    public abstract JToken ToToken(FieldNode field, object value);

    /// <summary>Reads a token that is not <c>null</c>. Every deviation is a warning.</summary>
    public abstract FieldRead Read(FieldNode field, JToken token, Action<ConfigWarningCode, string> warn);

    protected static ArgumentException WrongType(FieldNode field, Type expected, object value) =>
        new(
            "The field '"
                + field.Key
                + "' needs a value of type "
                + expected.Name
                + " but got "
                + value.GetType().Name
                + "."
        );
}

/// <summary>A field whose value is one <typeparamref name="T"/> and that has no further rules than its limits.</summary>
internal class FieldCodec<TField, T> : FieldCodec
    where TField : FieldNode
    where T : notnull
{
    private readonly Func<TField, object?> _default;
    private readonly Func<T, JToken> _toToken;
    private readonly Func<TField, JToken, Parsed<T>> _fromToken;
    private readonly Action<TField, T, Action<string>>? _check;
    private readonly Func<T, T>? _normalize;

    public FieldCodec(
        Func<TField, object?> getDefault,
        Func<T, JToken> toToken,
        Func<TField, JToken, Parsed<T>> fromToken,
        Action<TField, T, Action<string>>? check = null,
        Func<T, T>? normalize = null
    )
    {
        _default = getDefault;
        _toToken = toToken;
        _fromToken = fromToken;
        _check = check;
        _normalize = normalize;
    }

    public override object? DefaultOf(FieldNode field) => _default((TField)field);

    public override object? Normalize(FieldNode field, object value) =>
        value is T typed ? (_normalize is null ? typed : _normalize(typed)) : throw WrongType(field, typeof(T), value);

    public override JToken ToToken(FieldNode field, object value) => _toToken((T)value);

    public override FieldRead Read(FieldNode field, JToken token, Action<ConfigWarningCode, string> warn)
    {
        Parsed<T> parsed = _fromToken((TField)field, token);
        if (parsed.Problem is not null)
        {
            warn(ConfigWarningCode.InvalidValue, parsed.Problem + " The default is used.");
            return FieldRead.Invalid;
        }

        _check?.Invoke((TField)field, parsed.Value, message => warn(ConfigWarningCode.ValueOutOfRange, message));
        return FieldRead.Of(parsed.Value);
    }
}
