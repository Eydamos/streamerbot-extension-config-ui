using System.Windows;
using System.Windows.Controls;
using ExtensionConfigUi.Sandbox.Samples;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Library;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Sandbox;

/// <summary>The start window of the sandbox: one button for each sample.</summary>
internal sealed class SandboxWindow : FluentWindow
{
    private readonly SampleRunner _runner;

    /// <param name="dark">The theme of the windows that the buttons open, or <c>null</c> for the theme of Windows.</param>
    public SandboxWindow(bool? dark)
    {
        _runner = new SampleRunner(dark);
        Title = "Config UI sandbox";
        Width = 360;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var list = new StackPanel { Margin = new Thickness(16) };
        list.Children.Add(
            new System.Windows.Controls.TextBlock
            {
                Text = "Open a config in the window of the library:",
                Margin = new Thickness(0, 0, 0, 12),
            }
        );
        foreach (Sample sample in SampleCatalog.All)
        {
            Sample current = sample;
            var button = new Wpf.Ui.Controls.Button
            {
                Content = sample.Name,
                Margin = new Thickness(0, 0, 0, 8),
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            button.Click += (_, _) => _runner.Open(current);
            list.Children.Add(button);
        }

        var tooOld = new Wpf.Ui.Controls.Button
        {
            Content = "Library too old",
            Margin = new Thickness(0, 8, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        tooOld.Click += (_, _) =>
            new LibraryTooOldWindow(
                new LibraryTooOldViewModel(UiLocalizer.ForWindowsUiCulture(), "0.4.0", "1.2.0"),
                dark
            ).ShowDialog();
        list.Children.Add(tooOld);

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition());
        root.Children.Add(new TitleBar { Title = Title });
        Grid.SetRow(list, 1);
        root.Children.Add(list);
        Content = root;
    }
}
