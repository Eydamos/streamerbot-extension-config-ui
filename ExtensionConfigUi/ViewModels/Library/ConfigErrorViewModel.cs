using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Library;

/// <summary>The texts of the window that tells the user that the config could not be opened.</summary>
internal sealed class ConfigErrorViewModel
{
    public ConfigErrorViewModel(UiLocalizer localizer, string details)
    {
        Guard.NotNull(localizer, nameof(localizer));
        Title = localizer.Get(WindowKeys.ErrorTitle);
        Message = localizer.Get(WindowKeys.ErrorMessage);
        DetailsText = localizer.Get(WindowKeys.ErrorDetails, Guard.NotNull(details, nameof(details)));
        CloseText = localizer.Get(ButtonKeys.Close);
    }

    public string Title { get; }

    public string Message { get; }

    /// <summary>The reason. Its words come from the library or from the host, so they are not translated.</summary>
    public string DetailsText { get; }

    public string CloseText { get; }
}
