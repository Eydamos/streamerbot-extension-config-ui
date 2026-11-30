namespace ExtensionConfigUi.Storage.Writing;

/// <summary>What the user decided about variables that belong to someone else.</summary>
internal enum ConflictResolution
{
    /// <summary>No answer. A conflict stops the write.</summary>
    None,

    /// <summary>Keep the stored values: the form got them, the variables are written with the new owner.</summary>
    KeepStoredValues,

    /// <summary>Start again: the stored content is replaced. Unrecognizable or foreign values are backed up first.</summary>
    ReplaceStoredValues,
}
