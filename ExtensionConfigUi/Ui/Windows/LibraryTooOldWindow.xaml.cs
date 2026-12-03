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
        : this(texts, null) { }

    /// <summary>Shows the texts in the dark or the light look. Without a value, the window uses the look of Streamer.bot.</summary>
    public LibraryTooOldWindow(LibraryTooOldViewModel texts, bool? dark)
    {
        if (dark is { } useDark)
        {
            ThemeSetup.Apply(this, useDark);
        }
        else
        {
            ThemeSetup.Apply(this);
        }

        InitializeComponent();
        DataContext = Guard.NotNull(texts, nameof(texts));
        Download.NavigateUri = DownloadAddress;
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
