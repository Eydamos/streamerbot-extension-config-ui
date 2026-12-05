namespace ExtensionConfigUi.Api.Results;

/// <summary>How the config window ended.</summary>
public enum ConfigUiStatus
{
    /// <summary>The user saved. The values and the schema are written.</summary>
    Saved,

    /// <summary>The user closed the window without saving. Nothing was written.</summary>
    Cancelled,

    /// <summary>
    /// A variable of the config belongs to another extension and the user cancelled the conflict dialog. Nothing was
    /// written. <see cref="ConfigUiResult.Conflicts"/> names the variables.
    /// </summary>
    Conflict,

    /// <summary>Reading, writing or opening the window failed. <see cref="ConfigUiResult.Message"/> says why.</summary>
    Failed,

    /// <summary>
    /// The installed library is older than the config needs, or the stored data have a newer format. The window told the
    /// user. Nothing was read or written.
    /// </summary>
    LibraryTooOld,
}
