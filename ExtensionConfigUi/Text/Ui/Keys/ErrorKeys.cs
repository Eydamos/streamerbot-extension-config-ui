namespace ExtensionConfigUi.Text.Ui.Keys;

/// <summary>The keys of the texts for errors in the input of a field.</summary>
internal static class ErrorKeys
{
    public const string Required = "error.required";

    public const string MissingDate = "error.date.missing";

    public const string NotANumber = "error.number.invalid";

    public const string NotAWholeNumber = "error.number.not_whole";

    public const string BelowMin = "error.range.min";

    public const string AboveMax = "error.range.max";

    public const string OutOfRange = "error.range.between";

    public const string NotOnStep = "error.step";

    public const string NotAnOption = "error.option.invalid";

    public const string TooFewSelected = "error.selection.min";

    public const string TooManySelected = "error.selection.max";
}
