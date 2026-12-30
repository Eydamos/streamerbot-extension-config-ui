namespace ExtensionConfigUi.Text.Ui.Keys;

/// <summary>
/// The keys of the reasons why something failed. The name says what happened, not where the text shows: the log, the
/// results and the windows use them.
/// </summary>
internal static class FailureKeys
{
    public const string Reading = "failure.reading";

    public const string LibraryTooOld = "failure.too_old";

    public const string Window = "failure.window";

    public const string ClosedWithoutResult = "failure.closed";
}
