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
    public ConfigWindow(ConfigFormViewModel form)
        : this(form, null) { }

    /// <summary>Shows the form in the dark or the light look. Without a value, the window uses the look of Streamer.bot.</summary>
    public ConfigWindow(ConfigFormViewModel form, bool? dark)
    {
        if (dark is { } useDark)
        {
            ThemeSetup.Apply(this, useDark);
        }
        else
        {
            ThemeSetup.Apply(this);
        }

        AddTemplates("FieldTemplates.xaml");
        AddTemplates("StructureTemplates.xaml");
        InitializeComponent();
        DataContext = Guard.NotNull(form, nameof(form));
    }

    private void AddTemplates(string fileName) =>
        Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri("/ExtensionConfigUi;component/Ui/Templates/" + fileName, UriKind.Relative),
            }
        );
}
