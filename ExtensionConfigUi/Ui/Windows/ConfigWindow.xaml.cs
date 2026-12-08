using System;
using System.ComponentModel;
using System.Windows;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Dialogs;
using ExtensionConfigUi.Ui.Theme;
using ExtensionConfigUi.ViewModels.Form;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Windows;

/// <summary>
/// The window of the config. It shows a <see cref="ConfigFormViewModel"/> and holds no logic of its own: the
/// <see cref="ConfigSession"/> decides what happens.
/// </summary>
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

    // The session that runs in this window, or null before Open and after its start failed.
    private ConfigSession? _session;

    /// <summary>The dialogs of a session, shown in this window. <see cref="Open"/> uses them, the tests and the sandbox too.</summary>
    public IConfigDialogs CreateDialogs(UiText text) => new WindowDialogs(DialogHost, text);

    /// <summary>Shows a form without a session. The tests and the sandbox use it.</summary>
    public void ShowForm(ConfigFormViewModel form) => DataContext = Guard.NotNull(form, nameof(form));

    /// <summary>
    /// Runs the session in this window: when the window shows, the session starts and the form appears. The window closes
    /// when the session ends. If the user closes it before, the session decides, for example after it asked to discard
    /// the changes.
    /// </summary>
    public void Open(ConfigSession session, UiText text)
    {
        Guard.NotNull(session, nameof(session));
        Guard.NotNull(text, nameof(text));
        _session = session;
        session.Finished += (_, _) => Close();
        ContentRendered += (_, _) =>
        {
            ConfigFormViewModel? form;
            try
            {
                form = session.Start(CreateDialogs(text));
            }
            catch
            {
                // Without a form the session cannot end, so the window closes on its own. ShowRunner reports the error.
                _session = null;
                Close();
                throw;
            }

            if (form is not null)
            {
                ShowForm(form);
            }
        };
    }

    // A window cannot close itself while it closes, so the session runs after this event. It closes the window when it ends.
    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (_session is not { IsFinished: false } session)
        {
            return;
        }

        e.Cancel = true;
        Dispatcher.BeginInvoke(new Action(session.RequestClose));
    }

    private void AddTemplates(string fileName) =>
        Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri("/ExtensionConfigUi;component/Ui/Templates/" + fileName, UriKind.Relative),
            }
        );
}
