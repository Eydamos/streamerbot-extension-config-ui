namespace ExtensionConfigUi.Storage;

/// <summary>The texts of the failures that reading and writing report, in English.</summary>
internal static class StorageMessages
{
    /// <summary>The stored data has a newer format than this library reads.</summary>
    public const string LibraryTooOld = "The stored data needs a newer version of the library.";

    /// <summary>A variable belongs to someone else and the user has not answered yet.</summary>
    public const string Conflict = "A variable belongs to another extension or holds data of an unknown origin.";

    public static string ReadingFailed(string error) => "Reading the stored config failed: " + error;

    public static string WritingFailed(string error) => "Saving the config failed: " + error;

    public static string WritingValuesFailed(string error) => "Saving the values failed: " + error;
}
