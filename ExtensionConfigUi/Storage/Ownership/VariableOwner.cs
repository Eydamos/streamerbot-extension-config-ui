using ExtensionConfigUi.Json.Common;

namespace ExtensionConfigUi.Storage.Ownership;

/// <summary>Whose content a stored variable holds, seen from the extension that asks.</summary>
internal enum OwnerState
{
    /// <summary>The variable is missing, empty or only white space. This is no conflict.</summary>
    Missing,

    /// <summary>The variable has our format and the <c>$author</c> of the asking extension.</summary>
    Ours,

    /// <summary>The variable has our format and the <c>$author</c> of another extension.</summary>
    Foreign,

    /// <summary>
    /// The content is not recognizable as our format with an owner: no JSON object, no <c>$format</c>, no
    /// <c>$author</c>, or a number or plain text.
    /// </summary>
    Unknown,
}

/// <summary>The state of one stored variable. <see cref="OwnerState.Foreign"/> and <see cref="OwnerState.Unknown"/> are conflicts.</summary>
internal sealed class VariableOwner
{
    public VariableOwner(string variableName, OwnerState state, string? text, JsonMeta? meta)
    {
        VariableName = variableName;
        State = state;
        Text = text;
        Meta = meta;
    }

    public string VariableName { get; }

    public OwnerState State { get; }

    /// <summary>The stored text, or <c>null</c> if there is none.</summary>
    public string? Text { get; }

    /// <summary>
    /// The metadata if the content is a JSON object with a valid <c>$format</c>. It is also set for <see cref="OwnerState.Unknown"/>
    /// content without an <c>$author</c>, so a newer format is found even then.
    /// </summary>
    public JsonMeta? Meta { get; }

    /// <summary>The stored <c>$author</c>, or <c>null</c> if there is none.</summary>
    public string? Author => Meta?.Author;

    public bool IsConflict => State is OwnerState.Foreign or OwnerState.Unknown;

    /// <summary>True if the variable was written by a newer library with an incompatible format.</summary>
    public bool HasNewerFormat => Meta is not null && Meta.Format.Major > FormatVersion.Current.Major;
}
