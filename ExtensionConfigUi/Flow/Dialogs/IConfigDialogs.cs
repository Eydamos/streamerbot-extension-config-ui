namespace ExtensionConfigUi.Flow.Dialogs;

/// <summary>
/// The dialogs of a session. Each one shows in the config window and waits for the answer, so the methods return only when
/// the user answered. The window implements them with dialogs of Wpf.Ui, the tests with a fake.
/// </summary>
internal interface IConfigDialogs
{
    /// <summary>Asks what to do with variables that belong to someone else.</summary>
    ConflictAnswer ConfirmConflict(ConflictView view);

    /// <summary>Asks whether the changes may be discarded. <c>true</c> discards them, <c>false</c> continues to edit.</summary>
    bool ConfirmDiscard();

    /// <summary>Tells that the old content of a variable was saved to a backup variable.</summary>
    void ShowBackupInfo(string variableName, string backupName);
}
