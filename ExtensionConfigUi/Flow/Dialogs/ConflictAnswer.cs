namespace ExtensionConfigUi.Flow.Dialogs;

/// <summary>The answer of the user in the conflict dialog.</summary>
internal enum ConflictAnswer
{
    /// <summary>Start with the stored values and write them under this extension. Only offered if they can be read.</summary>
    KeepValues,

    /// <summary>Start with the default values ("Start fresh" or "Overwrite"). Foreign content is backed up first.</summary>
    Replace,

    /// <summary>Change nothing.</summary>
    Cancel,
}
