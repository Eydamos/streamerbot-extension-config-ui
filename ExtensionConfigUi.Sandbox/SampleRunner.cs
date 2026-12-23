using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Sandbox.Hosting;
using ExtensionConfigUi.Sandbox.Samples;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Windows;

namespace ExtensionConfigUi.Sandbox;

/// <summary>
/// Opens a sample in the config window the way the library does: a <see cref="ConfigSession"/> reads the stored values, asks
/// about a conflict, shows the form and saves. The variables stay in memory, so a second start of the same sample shows what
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

        var localizer = UiLocalizer.ForWindowsUiCulture();
        var window = new ConfigWindow(_dark);
        var session = new ConfigSession(
            description,
            new ConfigStorage(store),
            localizer,
            window.CreateDialogs(localizer)
        );
        session.Prepare();
        if (session.Outcome is { } early)
        {
            // Reading failed or the data are too new. The library shows no config window then.
            MessageBox.Show(early.Status + ": " + early.Message, sample.Name);
            return;
        }

        window.Open(session);
        window.ShowDialog();

        // Without an outcome the window closed in another way, for example when the sandbox shut down.
        Debug.WriteLine(
            "Session of " + sample.Name + " ended: " + (session.Outcome?.Status.ToString() ?? "no outcome")
        );
    }
}
