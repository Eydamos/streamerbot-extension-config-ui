namespace ExtensionConfigUi.Text.Ui.Keys;

/// <summary>The keys of the texts in the info bar: warnings of reading and saving, and notes about the version.</summary>
internal static class NoticeKeys
{
    public const string UnreadableValues = "notice.unreadable";

    public const string InvalidValue = "notice.invalid";

    public const string OptionRemoved = "notice.option.removed";

    public const string ValueOutOfRange = "notice.out_of_range";

    public const string VersionUnknown = "notice.version.unknown";

    public const string StoredVersionNewer = "notice.version.newer";

    public const string VersionMismatch = "notice.version.mismatch";

    public const string BackupCreated = "notice.backup";

    public const string RollbackFailed = "notice.rollback";

    public const string OwnerMismatch = "notice.owner";

    public const string OwnerMismatchUnknown = "notice.owner.unknown";

    public const string VersionUpdated = "notice.version.updated";

    public const string VersionChangedMajor = "notice.version.major";

    /// <summary>Writing failed. The argument is the message of the storage, in English.</summary>
    public const string SaveFailed = "notice.save.failed";

    public const string SaveFailedLibraryTooOld = "notice.save.too_old";
}
