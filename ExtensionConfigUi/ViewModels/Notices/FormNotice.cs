using ExtensionConfigUi.Internal;

namespace ExtensionConfigUi.ViewModels.Notices;

internal enum NoticeSeverity
{
    Information,
    Warning,
    Error,
}

/// <summary>A message for the info bar at the top of the window, already in the language of the user.</summary>
internal sealed class FormNotice
{
    public FormNotice(NoticeSeverity severity, string text, string? fieldKey = null)
    {
        Severity = severity;
        Text = Guard.NotNull(text, nameof(text));
        FieldKey = fieldKey;
    }

    public NoticeSeverity Severity { get; }

    public string Text { get; }

    /// <summary>The key of the field that the message is about, or <c>null</c> if it is about the whole config.</summary>
    public string? FieldKey { get; }
}
