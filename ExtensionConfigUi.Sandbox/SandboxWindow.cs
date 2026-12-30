using System.Windows;
using System.Windows.Controls;
using ExtensionConfigUi.Sandbox.Samples;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Sandbox;

/// <summary>The start window of the sandbox: one button for each sample.</summary>
internal sealed class SandboxWindow : FluentWindow
{
    private readonly SampleRunner _runner = new();

    public SandboxWindow()
    {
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

        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition());
        root.Children.Add(new TitleBar { Title = Title });
        Grid.SetRow(list, 1);
        root.Children.Add(list);
        Content = root;
    }
}
