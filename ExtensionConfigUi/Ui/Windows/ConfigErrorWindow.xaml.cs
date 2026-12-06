using System.Windows;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Ui.Theme;
using ExtensionConfigUi.ViewModels.Library;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Windows;

/// <summary>Tells the user that the config could not be opened, and why.</summary>
internal sealed partial class ConfigErrorWindow : FluentWindow
{
    public ConfigErrorWindow(ConfigErrorViewModel texts, bool? dark)
    {
        ThemeSetup.Apply(this, dark);
        InitializeComponent();
        DataContext = Guard.NotNull(texts, nameof(texts));
    }

    private void OnClose(object sender, RoutedEventArgs e) => Close();
}
