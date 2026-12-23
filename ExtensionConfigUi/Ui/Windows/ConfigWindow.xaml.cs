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

    /// <summary>The dialogs of a session, shown in this window.</summary>
    public IConfigDialogs CreateDialogs(UiLocalizer localizer) => new WindowDialogs(DialogHost, localizer);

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
        CancelEventHandler closing = (_, e) => OnClosing(session, e);
        Closing += closing;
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
                Closing -= closing;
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
    private void OnClosing(ConfigSession session, CancelEventArgs e)
    {
        if (session.IsFinished)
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
