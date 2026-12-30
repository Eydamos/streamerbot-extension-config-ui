using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.Storage;

/// <summary>The texts of the failures that reading and writing report. A plain string is English.</summary>
internal static class StorageMessages
{
    /// <summary>A variable belongs to someone else and the user has not answered yet.</summary>
    public const string Conflict = "A variable belongs to another extension or holds data of an unknown origin.";

    public static LocalizableText ReadingFailed(string error) => new(FailureKeys.Reading, error);

    public static string WritingFailed(string error) => "Saving the config failed: " + error;

    public static string WritingValuesFailed(string error) => "Saving the values failed: " + error;
}
