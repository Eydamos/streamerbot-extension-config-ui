using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Storage.Writing;

namespace ExtensionConfigUi.Flow.Dialogs;

/// <summary>What the conflict dialog shows: the config, the variables that belong to someone else, and the answers.</summary>
internal sealed class ConflictView
{
    public ConflictView(string title, IReadOnlyList<ConfigConflict> conflicts, bool canKeep)
    {
        Title = Guard.NotNull(title, nameof(title));
        Conflicts = Guard.NotNull(conflicts, nameof(conflicts));
        if (conflicts.Count == 0)
        {
            throw new ArgumentException("A conflict needs at least one variable.", nameof(conflicts));
        }

        CanKeep = canKeep;
    }

    /// <summary>The title of the config in the language of the user.</summary>
    public string Title { get; }

    /// <summary>Each variable with its owner and the extension that wants to write. All rows get one answer.</summary>
    public IReadOnlyList<ConfigConflict> Conflicts { get; }

    /// <summary>
    /// True if the dialog offers <see cref="ConflictAnswer.KeepValues"/>. The answer <see cref="ConflictAnswer.Replace"/> is then
    /// "Start fresh", else "Overwrite".
    /// </summary>
    public bool CanKeep { get; }
}
