namespace ExtensionConfigUi.Validation.Input.Parsing;

/// <summary>
/// The result of reading a number from text: a value, no value (the text is empty) or an error. An empty text is no
/// error, the rule for required fields reports it.
/// </summary>
internal readonly struct ParseResult<T>
    where T : struct
{
    private ParseResult(T? value, bool isValid)
    {
        Value = value;
        IsValid = isValid;
    }

    /// <summary>False if the text is not a number.</summary>
    public bool IsValid { get; }

    /// <summary>The number, or <c>null</c> if the text is empty or not valid.</summary>
    public T? Value { get; }

    public static ParseResult<T> Of(T? value) => new(value, true);

    public static ParseResult<T> Invalid() => new(null, false);
}
