namespace ExtensionConfigUi.Flow.Session;

/// <summary>The messages of <see cref="ConfigSession"/>, in English.</summary>
internal static class SessionMessages
{
    public static string LibraryTooOld(string installed, string required) =>
        "The config needs version " + required + " of the library, but version " + installed + " is installed.";
}
