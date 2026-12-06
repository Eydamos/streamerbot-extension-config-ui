using System.Windows;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Ui.Theme;
using ExtensionConfigUi.ViewModels.Library;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Windows;

/// <summary>
/// Tells the user why the library shows no form: the installed library is too old for the config, or the config could not be
/// opened. Esc and the button close it.
/// </summary>
internal sealed partial class MessageWindow : FluentWindow
{
    public MessageWindow(MessageViewModel texts, bool? dark)
    {
        ThemeSetup.Apply(this, dark);
        InitializeComponent();
        DataContext = Guard.NotNull(texts, nameof(texts));
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
