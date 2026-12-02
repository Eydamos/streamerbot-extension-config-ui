using System.Windows;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Ui.Theme;
using ExtensionConfigUi.ViewModels.Library;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Windows;

/// <summary>
/// Tells the user that the installed library is too old for the config, and links to the page of the releases. Esc and the
/// button close it.
/// </summary>
internal sealed partial class LibraryTooOldWindow : FluentWindow
{
    /// <summary>The page with the releases of the library. It is the only place that holds this address.</summary>
    public const string DownloadAddress = "https://github.com/Eydamos/streamerbot-extension-config-ui/releases";

    public LibraryTooOldWindow(LibraryTooOldViewModel texts)
    {
        ThemeSetup.Apply(this);
        InitializeComponent();
        DataContext = Guard.NotNull(texts, nameof(texts));
        Download.NavigateUri = DownloadAddress;
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
