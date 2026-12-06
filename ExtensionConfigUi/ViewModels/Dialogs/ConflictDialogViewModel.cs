using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Dialogs;

/// <summary>
/// The texts of the conflict dialog and the answer of its first button. The first button keeps the values if the dialog
/// offers it, else it replaces them. The second button is there only with "Keep values" and replaces them. Closing cancels.
/// </summary>
internal sealed class ConflictDialogViewModel
{
    /// <param name="view">The config and the variables that belong to someone else.</param>
    /// <param name="text">The texts in the language of the user.</param>
    public ConflictDialogViewModel(ConflictView view, UiText text)
    {
        Guard.NotNull(view, nameof(view));
        Guard.NotNull(text, nameof(text));
        Title = text.Get(DialogKeys.ConflictTitle);
        Message = text.Get(DialogKeys.ConflictMessage, view.Title);
        VariableHeader = text.Get(DialogKeys.ConflictVariable);
        OwnerHeader = text.Get(DialogKeys.ConflictOwner);
        string unknown = text.Get(DialogKeys.ConflictOwnerUnknown);
        Rows = view
            .Conflicts.Select(conflict => new ConflictRowViewModel(
                conflict.VariableName,
                conflict.StoredAuthor ?? unknown
            ))
            .ToList();
        WriterText = text.Get(DialogKeys.ConflictWriter, view.Conflicts[0].NewAuthor);
        CanKeep = view.CanKeep;
        Hints = CanKeep
            ? new[] { text.Get(DialogKeys.ConflictKeepHint), text.Get(DialogKeys.ConflictFreshHint) }
            : new[] { text.Get(DialogKeys.ConflictOverwriteHint) };
        PrimaryText = text.Get(CanKeep ? DialogKeys.ConflictKeep : DialogKeys.ConflictOverwrite);
        SecondaryText = CanKeep ? text.Get(DialogKeys.ConflictFresh) : string.Empty;
        CancelText = text.Get(ButtonKeys.Cancel);
    }

    public string Title { get; }

    /// <summary>The sentence with the title of the config.</summary>
    public string Message { get; }

    public string VariableHeader { get; }

    public string OwnerHeader { get; }

    /// <summary>Each variable with its owner, or "unknown" if the owner cannot be read.</summary>
    public IReadOnlyList<ConflictRowViewModel> Rows { get; }

    /// <summary>The extension that wants to write.</summary>
    public string WriterText { get; }

    /// <summary>What each answer does.</summary>
    public IReadOnlyList<string> Hints { get; }

    public bool CanKeep { get; }

    public string PrimaryText { get; }

    /// <summary>The text of the second button ("Start fresh"), or an empty text if the dialog has no second button.</summary>
    public string SecondaryText { get; }

    public string CancelText { get; }

    public ConflictAnswer PrimaryAnswer => CanKeep ? ConflictAnswer.KeepValues : ConflictAnswer.Replace;
}
