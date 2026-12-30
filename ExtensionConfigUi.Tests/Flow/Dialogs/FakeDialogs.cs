using System;
using System.Collections.Generic;
using ExtensionConfigUi.Flow.Dialogs;

namespace ExtensionConfigUi.Tests.Flow.Dialogs;

/// <summary>
/// Dialogs for the tests of a session. They record what they showed and answer from a queue. <see cref="WhileOpen"/> runs
/// while a dialog is open, so a test can call the session again at that time.
/// </summary>
internal sealed class FakeDialogs : IConfigDialogs
{
    private readonly Queue<ConflictAnswer> _conflictAnswers = new();
    private readonly Queue<bool> _discardAnswers = new();

    /// <summary>The conflict dialogs that were shown, in order.</summary>
    public List<ConflictView> Conflicts { get; } = new();

    /// <summary>How often the dialog "discard the changes?" was shown.</summary>
    public int DiscardQuestions { get; private set; }

    /// <summary>The backups that were shown, as "variable -> backup".</summary>
    public List<string> Backups { get; } = new();

    /// <summary>Runs in each dialog before it answers.</summary>
    public Action? WhileOpen { get; set; }

    public FakeDialogs AnswerConflict(ConflictAnswer answer)
    {
        _conflictAnswers.Enqueue(answer);
        return this;
    }

    public FakeDialogs AnswerDiscard(bool discard)
    {
        _discardAnswers.Enqueue(discard);
        return this;
    }

    public ConflictAnswer ConfirmConflict(ConflictView view)
    {
        Conflicts.Add(view);
        WhileOpen?.Invoke();
        return _conflictAnswers.Dequeue();
    }

    public bool ConfirmDiscard()
    {
        DiscardQuestions++;
        WhileOpen?.Invoke();
        return _discardAnswers.Dequeue();
    }

    public void ShowBackupInfo(string variableName, string backupName)
    {
        Backups.Add(variableName + " -> " + backupName);
        WhileOpen?.Invoke();
    }
}
