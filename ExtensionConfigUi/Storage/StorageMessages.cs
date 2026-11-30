namespace ExtensionConfigUi.Storage;

/// <summary>The texts of the failures that reading and writing report, in English.</summary>
internal static class StorageMessages
{
    /// <summary>The stored data has a newer format than this library reads.</summary>
    public const string LibraryTooOld = "The stored data needs a newer version of the library.";

    public static string ReadingFailed(string error) => "Reading the stored config failed: " + error;
}
