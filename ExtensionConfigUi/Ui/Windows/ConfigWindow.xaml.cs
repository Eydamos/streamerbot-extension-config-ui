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

/// <summary>The window of the config. It shows a <see cref="ConfigFormViewModel"/> and holds no logic of its own.</summary>
/// <remarks>The <see cref="ConfigSession"/> decides what happens.</remarks>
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
    public IConfigDialogs CreateDialogs(UiLocalizer localizer) => new WindowDialogs(DialogHost, localizer);

    /// <summary>Shows the form in the window. The title of the window is the title of the form.</summary>
    public void ShowForm(ConfigFormViewModel form)
    {
        Title = Guard.NotNull(form, nameof(form)).Title;
        DataContext = form;
    }

    /// <summary>
    /// Runs the session in this window: when the window shows, the session starts and the form appears. The window closes
    /// when the session ends. If the user closes it before, the session decides, for example after it asked to discard
    /// the changes.
    /// </summary>
    public void Open(ConfigSession session, UiLocalizer localizer)
    {
        Guard.NotNull(session, nameof(session));
        Guard.NotNull(localizer, nameof(localizer));
        Title = session.Title;
        _session = session;
        session.Finished += (_, _) => Close();
        ContentRendered += (_, _) =>
        {
            ConfigFormViewModel? form;
            try
            {
                form = session.Start(CreateDialogs(localizer));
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
    // base.OnClosing raises Closing, so it comes last: the handlers must see that the close is cancelled.
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_session is { IsFinished: false } session)
        {
            e.Cancel = true;
            Dispatcher.BeginInvoke(new Action(session.RequestClose));
        }

        base.OnClosing(e);
    }

    private void AddTemplates(string fileName) =>
        Resources.MergedDictionaries.Add(
            new ResourceDictionary
            {
                Source = new Uri("/ExtensionConfigUi;component/Ui/Templates/" + fileName, UriKind.Relative),
            }
        );
}
