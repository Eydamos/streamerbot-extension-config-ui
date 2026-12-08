namespace ExtensionConfigUi.Flow.Session;

/// <summary>How a session ended.</summary>
internal enum SessionStatus
{
    /// <summary>The values were written.</summary>
    Saved,

    /// <summary>The user closed the window without saving.</summary>
    Cancelled,

    /// <summary>The variables belong to someone else and the user cancelled the conflict dialog. Nothing was written.</summary>
    Conflict,

    /// <summary>Reading or writing failed. The message says why.</summary>
    Failed,

    /// <summary>The stored data have a newer format than this library knows. Nothing was written.</summary>
    LibraryTooOld,
}
