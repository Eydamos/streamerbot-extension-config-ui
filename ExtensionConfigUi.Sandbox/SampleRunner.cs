using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Show;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Sandbox.Hosting;
using ExtensionConfigUi.Sandbox.Samples;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Host;

namespace ExtensionConfigUi.Sandbox;

/// <summary>
/// Opens a sample in the config window the way <c>ConfigUi.Show</c> does, with <see cref="ShowRunner"/> and the real
/// windows, but on the thread of the sandbox. The variables stay in memory, so a second start of the same sample shows what
/// was saved.
/// </summary>
internal sealed class SampleRunner
{
    private readonly Dictionary<string, InMemoryVariableStore> _stores = new();
    private readonly bool? _dark;

    /// <param name="dark">The theme of the config window, or <c>null</c> for the theme of Windows.</param>
    public SampleRunner(bool? dark) => _dark = dark;

    public void Open(Sample sample)
    {
        ConfigDescription description = sample.Build().Description;
        if (!_stores.TryGetValue(sample.Name, out InMemoryVariableStore? store))
        {
            store = new InMemoryVariableStore();
            sample.Stored(store);
            _stores[sample.Name] = store;
        }

        ConfigUiResult result = ShowRunner.Run(
            description,
            store,
            // The sandbox window is the owner, so the lock can be tested here too.
            new WindowScreen(_dark, new WindowInteropHelper(Application.Current.MainWindow).Handle),
            UiLocalizer.ForWindowsUiCulture()
        );
        Debug.WriteLine("Result of " + sample.Name + ": " + result);
        if (result.Status == ConfigUiStatus.Failed)
        {
            MessageBox.Show(result.ToString(), sample.Name);
        }
    }
}
