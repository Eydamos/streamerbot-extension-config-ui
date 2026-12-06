using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Library;

/// <summary>The texts of the window that tells the user that the config could not be opened.</summary>
internal sealed class ConfigErrorViewModel
{
    public ConfigErrorViewModel(UiText text, string details)
    {
        Guard.NotNull(text, nameof(text));
        Title = text.Get(WindowKeys.ErrorTitle);
        Message = text.Get(WindowKeys.ErrorMessage);
        DetailsText = text.Get(WindowKeys.ErrorDetails, Guard.NotNull(details, nameof(details)));
        CloseText = text.Get(ButtonKeys.Close);
    }

    public string Title { get; }

    public string Message { get; }

    /// <summary>The reason. Its words come from the library or from the host, so they are not translated.</summary>
    public string DetailsText { get; }

    public string CloseText { get; }
}
