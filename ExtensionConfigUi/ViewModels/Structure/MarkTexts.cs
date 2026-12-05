using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>
/// The texts of the marks, in the language of the user. "New" is the text of the badge. The texts of the error and the change
/// are the tooltips of their symbols and the names that a screen reader reads.
/// </summary>
internal sealed class MarkTexts
{
    public MarkTexts(UiText text)
    {
        Guard.NotNull(text, nameof(text));
        New = text.Get(MarkKeys.New);
        Error = text.Get(MarkKeys.Error);
        Changed = text.Get(MarkKeys.Changed);
    }

    public string New { get; }

    public string Error { get; }

    public string Changed { get; }
}
