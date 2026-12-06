namespace ExtensionConfigUi.Flow.Show;

/// <summary>The messages of <see cref="ShowRunner"/>, in English.</summary>
internal static class ShowMessages
{
    public const string ClosedWithoutResult = "The config window closed without a result.";

    public const string MainWindowNotFound =
        "The main window of Streamer.bot was not found. The window opens without locking it.";

    public static string WindowFailed(string error) => "The config window failed: " + error;
}
