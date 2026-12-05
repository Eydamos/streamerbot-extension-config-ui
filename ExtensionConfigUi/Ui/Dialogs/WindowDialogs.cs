using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Dialogs;
using Wpf.Ui.Controls;
using TextBlock = System.Windows.Controls.TextBlock;

namespace ExtensionConfigUi.Ui.Dialogs;

/// <summary>
/// Shows the dialogs of a session in the config window, as dialogs of Wpf.Ui. Each method waits in a nested message loop
/// until the user answered, so the window stays alive while the session waits.
/// </summary>
/// <remarks>
/// The button that closes the dialog is the safe answer (Cancel, Keep editing, OK). The thread of the window needs a <see cref="DispatcherSynchronizationContext"/>. Without it the dialog continues on
/// another thread after its <c>await</c>.
/// </remarks>
internal sealed class WindowDialogs : IConfigDialogs
{
    // The width of the text in a dialog, so long texts wrap instead of making the dialog as wide as the window.
    private const double _contentWidth = 440;

    private readonly ContentDialogHost _host;
    private readonly UiLocalizer _localizer;

    public WindowDialogs(ContentDialogHost host, UiLocalizer localizer)
    {
        _host = Guard.NotNull(host, nameof(host));
        _localizer = Guard.NotNull(localizer, nameof(localizer));
    }

    public ConflictAnswer ConfirmConflict(ConflictView view)
    {
        var model = new ConflictDialogViewModel(view, _localizer);
        ContentDialog dialog = NewDialog(
            model.Title,
            new ConflictDialogContent { DataContext = model },
            model.PrimaryText,
            model.SecondaryText,
            model.CancelText
        );
        return Show(dialog) switch
        {
            ContentDialogResult.Primary => model.PrimaryAnswer,
            ContentDialogResult.Secondary => ConflictAnswer.Replace,
            _ => ConflictAnswer.Cancel,
        };
    }

    public bool ConfirmDiscard() =>
        ShowMessage(MessageDialogViewModel.Discard(_localizer)) == ContentDialogResult.Primary;

    public void ShowBackupInfo(string variableName, string backupName) =>
        ShowMessage(MessageDialogViewModel.Backup(_localizer, variableName, backupName));

    private ContentDialogResult ShowMessage(MessageDialogViewModel model) =>
        Show(
            NewDialog(
                model.Title,
                new TextBlock { Text = model.Message, TextWrapping = TextWrapping.Wrap },
                model.PrimaryText,
                null,
                model.CloseText
            )
        );

    // A button without a text (null) is hidden. The close button is the safe answer: it has the focus, Esc and the accent color.
    private ContentDialog NewDialog(
        string title,
        FrameworkElement content,
        string? primaryText,
        string? secondaryText,
        string closeText
    )
    {
        content.MaxWidth = _contentWidth;
        var dialog = new ContentDialog(_host)
        {
            Title = title,
            Content = content,
            PrimaryButtonText = primaryText ?? string.Empty,
            IsPrimaryButtonEnabled = primaryText is not null,
            SecondaryButtonText = secondaryText ?? string.Empty,
            IsSecondaryButtonEnabled = secondaryText is not null,
            CloseButtonText = closeText,
            DefaultButton = ContentDialogButton.Close,
            PrimaryButtonAppearance = ControlAppearance.Secondary,
            CloseButtonAppearance = ControlAppearance.Primary,
        };
        dialog.PreviewKeyDown += OnEscape;
        return dialog;
    }

    // The dialog of Wpf.Ui does not react to Esc itself. Hiding it gives no result, which counts as the safe answer.
    private static void OnEscape(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            ((ContentDialog)sender).Hide();
        }
    }

    // Waits for the answer in a nested message loop. The window keeps drawing and handling input meanwhile. The loop also
    // ends when the dispatcher shuts down, for example when Streamer.bot closes. There is no answer then, and waiting for one
    // would block the thread for good, so the dialog closes and counts as cancelled.
    private static ContentDialogResult Show(ContentDialog dialog)
    {
        Task<ContentDialogResult> answer = dialog.ShowAsync();
        var frame = new DispatcherFrame();
        answer.ContinueWith(_ => frame.Continue = false, TaskScheduler.FromCurrentSynchronizationContext());
        Dispatcher.PushFrame(frame);
        if (!answer.IsCompleted)
        {
            dialog.Hide();
            return ContentDialogResult.None;
        }

        return answer.GetAwaiter().GetResult();
    }
}
