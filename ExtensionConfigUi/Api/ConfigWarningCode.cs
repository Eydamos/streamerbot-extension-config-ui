namespace ExtensionConfigUi.Api;

/// <summary>
/// Identifies the kind of a <see cref="ConfigWarning"/>. The values arrive with the features that raise them (reading,
/// storing and migrating a config), so the enum grows with them.
/// </summary>
public enum ConfigWarningCode
{
    /// <summary>The stored values are not readable JSON of this library, so the defaults are used.</summary>
    UnreadableValues,

    /// <summary>A stored value has the wrong type or format, or is no longer an option, so the default is used.</summary>
    InvalidValue,

    /// <summary>Options of a multiple choice that no longer exist were removed from the stored value.</summary>
    OptionRemoved,

    /// <summary>A stored value is kept although it breaks the range, the step or the selection limits of its field.</summary>
    ValueOutOfRange,

    /// <summary>The stored version is missing or not a valid semantic version.</summary>
    VersionUnknown,

    /// <summary>The stored values were written by a newer version of the description than the one in use.</summary>
    StoredVersionNewer,

    /// <summary>The values and the schema were written by different versions, for example after an interrupted save.</summary>
    VersionMismatch,

    /// <summary>The old content of the values variable was saved to the backup variable before it was replaced.</summary>
    BackupCreated,

    /// <summary>Saving failed and the schema variable could not be restored, so values and schema may not match.</summary>
    RollbackFailed,

    /// <summary>A variable belongs to another extension or holds data of an unknown origin.</summary>
    OwnerMismatch,

    /// <summary>The values variable is missing, or a required field has no value yet and no default.</summary>
    MissingValues,
}
