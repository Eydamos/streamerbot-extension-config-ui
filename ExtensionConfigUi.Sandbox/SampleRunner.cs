using System.Collections.Generic;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Sandbox.Hosting;
using ExtensionConfigUi.Sandbox.Samples;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Notices;

namespace ExtensionConfigUi.Sandbox;

/// <summary>
/// Opens a sample in the config window the way the library does: read the stored values, build the form, show the window and
/// write the values on save. The variables stay in memory, so a second start of the same sample shows what was saved.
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
            _stores[sample.Name] = store;
        }

        ReadResult read = new ConfigStorage(store).Read(description);
        ConfigWindow? window = null;
        ConfigFormViewModel? form = null;
        form = FormLoader.Load(
            description,
            read,
            StartValues.Stored,
            UiLocalizer.ForWindowsUiCulture(),
            () => Save(description, store, form!, window!),
            () => window!.Close()
        );
        window = new ConfigWindow(_dark);
        window.ShowForm(form);
        window.ShowDialog();
    }

    private static void Save(
        ConfigDescription description,
        InMemoryVariableStore store,
        ConfigFormViewModel form,
        ConfigWindow window
    )
    {
        if (!form.TryBuildValues(out ConfigValues values))
        {
            return;
        }

        WriteResult result = new ConfigStorage(store).Write(description, values, ConflictResolution.None);
        if (result.Status == WriteStatus.Written)
        {
            window.Close();
            return;
        }

        form.Notices.Add(new FormNotice(NoticeSeverity.Error, result.Message ?? "Saving failed."));
    }
}
