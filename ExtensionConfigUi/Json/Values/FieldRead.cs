namespace ExtensionConfigUi.Json.Values;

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
