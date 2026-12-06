using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Library;

/// <summary>
/// The texts of the window that tells the user that the installed library is too old for a config. The window shows it
/// instead of the form.
/// </summary>
internal sealed class LibraryTooOldViewModel
{
    /// <param name="text">The texts in the language of the user.</param>
    /// <param name="installedVersion">The version of the installed library.</param>
    /// <param name="requiredVersion">The version that the config needs, for example <c>1.2.0</c> or <c>format 2.0.0</c>.</param>
    public LibraryTooOldViewModel(UiText text, string installedVersion, string requiredVersion)
    {
        Guard.NotNull(text, nameof(text));
        Title = text.Get(WindowKeys.LibraryTooOldTitle);
        Message = text.Get(WindowKeys.LibraryTooOldMessage);
        InstalledText = text.Get(
            WindowKeys.LibraryTooOldInstalled,
            Guard.NotNull(installedVersion, nameof(installedVersion))
        );
        RequiredText = text.Get(
            WindowKeys.LibraryTooOldRequired,
            Guard.NotNull(requiredVersion, nameof(requiredVersion))
        );
        DownloadText = text.Get(WindowKeys.LibraryTooOldDownload);
        CloseText = text.Get(ButtonKeys.Close);
    }

    public string Title { get; }

    public string Message { get; }

    public string InstalledText { get; }

    public string RequiredText { get; }

    public string DownloadText { get; }

    public string CloseText { get; }
}
