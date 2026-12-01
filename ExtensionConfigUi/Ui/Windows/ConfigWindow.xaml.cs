using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Ui.Theme;
using ExtensionConfigUi.ViewModels.Form;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Windows;

/// <summary>The window of the config. It shows a <see cref="ConfigFormViewModel"/> and holds no logic of its own.</summary>
internal sealed partial class ConfigWindow : FluentWindow
{
    public ConfigWindow(ConfigFormViewModel form)
    {
        ThemeSetup.Apply(this);
        InitializeComponent();
        DataContext = Guard.NotNull(form, nameof(form));
    }
}
