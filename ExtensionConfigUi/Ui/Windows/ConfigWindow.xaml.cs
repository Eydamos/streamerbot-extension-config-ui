using System;
using System.Windows;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Ui.Theme;
using ExtensionConfigUi.ViewModels.Form;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Windows;

/// <summary>The window of the config. It shows a <see cref="ConfigFormViewModel"/> and holds no logic of its own.</summary>
internal sealed partial class ConfigWindow : FluentWindow
{
    /// <summary>
    /// Builds the window in the dark or the light look. Without a value, the window uses the look of Streamer.bot. It is empty
    /// until <see cref="ShowForm"/>.
    /// </summary>
    public ConfigWindow(bool? dark)
    {
        ThemeSetup.Apply(this, dark);
        AddTemplates("FieldTemplates.xaml");
        AddTemplates("StructureTemplates.xaml");
        InitializeComponent();
    }

    /// <summary>Shows the form in the window. The title of the window is the title of the form.</summary>
    public void ShowForm(ConfigFormViewModel form)
    {
        Title = Guard.NotNull(form, nameof(form)).Title;
        DataContext = form;
    }

    private void AddTemplates(string fileName) =>
        Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri("/ExtensionConfigUi;component/Ui/Templates/" + fileName, UriKind.Relative),
            }
        );
}
