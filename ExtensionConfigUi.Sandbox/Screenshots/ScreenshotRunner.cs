using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Sandbox.Hosting;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;
using ExtensionConfigUi.Ui.Controls.Inputs;
using ExtensionConfigUi.Ui.Support;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using ExtensionConfigUi.ViewModels.Library;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Sandbox.Screenshots;

/// <summary>
/// Takes the screenshots for the wiki. For each <see cref="ScreenshotExample"/> it opens the config window in the culture, and saves
/// the fields (and an open pop-up) or the whole window as a PNG file. The window shows on the screen for a short time, because
/// a pop-up is only placed in a window that is shown.
/// </summary>
internal sealed class ScreenshotRunner
{
    /// <summary>The culture of the screenshots in the wiki, so the texts in the images match the texts of the pages.</summary>
    public static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");

    // The image of the message that a library is too old.
    private const string _libraryTooOldImage = "Showing-the-Config-Window/library-too-old.png";

    // The image of the message that the config could not be opened.
    private const string _configErrorImage = "Showing-the-Config-Window/config-error.png";

    // The time that the window and a pop-up need to show completely, including their animations.
    private static readonly TimeSpan _settleTime = TimeSpan.FromMilliseconds(500);

    // The height of a screenshot of the whole window. It is lower than the height of the window in Streamer.bot, because the
    // examples are small.
    private const double _windowHeight = 560;

    // The height of the window behind a dialog. The dialogs need more room than the small config.
    private const double _dialogWindowHeight = 520;

    // The small config behind the dialogs on the page "Saving and Conflicts".
    private static readonly ConfigDescription _subathonTimer = ConfigBuilder
        .Create("sandbox", "subathon_timer")
        .Title("Subathon Timer")
        .Integer("minutes", f => f.Label("Minutes per sub").Min(1).Max(60).Default(5))
        .Bool("paused", f => f.Label("Start paused").Default(false))
        .Build()
        .Description;

    private readonly string _folder;
    private readonly CultureInfo _culture;
    private readonly bool? _dark;

    /// <param name="folder">The folder for the images.</param>
    /// <param name="culture">The language of the texts and the format of the numbers and dates.</param>
    /// <param name="dark">The theme of all images, or <c>null</c> for the theme that the name of each example chooses.</param>
    public ScreenshotRunner(string folder, CultureInfo culture, bool? dark)
    {
        _folder = folder;
        _culture = culture;
        _dark = dark;
    }

    public async Task RunAsync(TextWriter log)
    {
        Directory.CreateDirectory(_folder);
        foreach (ScreenshotExample example in ScreenshotExample.All())
        {
            await TakeAsync(example);
            log.WriteLine(example.ImagePath);
        }

        foreach ((string imagePath, Action<IConfigDialogs, ConfigFormViewModel> show) in SavingAndConflicts())
        {
            await TakeWindowAsync(imagePath, show);
            log.WriteLine(imagePath);
        }

        await TakeMessageWindowAsync(
            new MessageWindow(
                MessageViewModel.LibraryTooOld(new UiLocalizer(_culture), "0.5.0", "1.2.0"),
                _dark ?? true
            ),
            _libraryTooOldImage
        );
        log.WriteLine(_libraryTooOldImage);
        await TakeMessageWindowAsync(
            new MessageWindow(
                MessageViewModel.Failed(
                    new UiLocalizer(_culture),
                    new LocalizableText(FailureKeys.Reading, "The variable could not be read.").In(
                        new UiLocalizer(_culture)
                    )
                ),
                _dark ?? true
            ),
            _configErrorImage
        );
        log.WriteLine(_configErrorImage);
    }

    // A message that ConfigUi.Show shows instead of the config window, for the page "Showing the Config Window".
    private async Task TakeMessageWindowAsync(Window window, string imagePath)
    {
        window.ShowActivated = false;
        window.Show();
        try
        {
            await SettleAsync();
            Save(
                WindowImages.RenderWindow(window, (Brush)window.FindResource("ApplicationBackgroundBrush")),
                imagePath
            );
        }
        finally
        {
            window.Close();
        }
    }

    private async Task TakeAsync(ScreenshotExample example)
    {
        ConfigFormViewModel form = NewForm(example.Build().Description);
        if (example.Folder)
        {
            form.SelectedPage = form.Pages.First(page => page.IsFolder);
        }

        ConfigWindow window = ShowWindow(form, _dark ?? !example.Light, example.WholeWindow ? _windowHeight : null);
        try
        {
            await SettleAsync();
            if (example.WithErrors)
            {
                form.ValidateAll();
                await SettleAsync();
            }

            FrameworkElement content = FormContent(window);
            if (example.Opened)
            {
                Open(content);
                await SettleAsync();
            }

            var background = (Brush)window.FindResource("ApplicationBackgroundBrush");
            Save(
                example.WholeWindow
                    ? WindowImages.RenderWindow(window, background)
                    : WindowImages.Render(window, content, background),
                example.ImagePath
            );
        }
        finally
        {
            window.Close();
        }
    }

    private ConfigFormViewModel NewForm(ConfigDescription description) =>
        FormLoader.Load(
            description,
            new ConfigStorage(new InMemoryVariableStore()).Read(description),
            StartValues.Stored,
            new UiLocalizer(_culture),
            () => { },
            () => { }
        );

    private static ConfigWindow ShowWindow(ConfigFormViewModel form, bool dark, double? height)
    {
        var window = new ConfigWindow(dark)
        {
            // Without the focus, no input shows the line of a focused input.
            ShowActivated = false,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };
        if (height is { } value)
        {
            window.Height = value;
        }

        window.ShowForm(form);
        window.Show();
        return window;
    }

    // The dialogs and the message of a failed save, for the page "Saving and Conflicts". Each one shows in the window of a
    // small config.
    private static IEnumerable<(
        string ImagePath,
        Action<IConfigDialogs, ConfigFormViewModel> Show
    )> SavingAndConflicts()
    {
        const string folder = "Saving-and-Conflicts/";
        yield return (folder + "conflict-keep.png", (dialogs, _) =>
            dialogs.ConfirmConflict(Conflict("bob.other_extension", true))
        );
        yield return (folder + "conflict-overwrite.png", (dialogs, _) =>
            dialogs.ConfirmConflict(Conflict(null, false))
        );
        yield return (folder + "discard.png", (dialogs, _) => dialogs.ConfirmDiscard());
        yield return (folder + "backup.png", (dialogs, _) =>
            dialogs.ShowBackupInfo(_subathonTimer.Name, VariableNames.Backup(_subathonTimer.Name))
        );
        yield return (folder + "save-failed.png", (_, form) =>
            form.ShowSaveFailure("The host refused the variable.", Array.Empty<ConfigWarning>())
        );
    }

    private static ConflictView Conflict(string? storedAuthor, bool canKeep) =>
        new(
            TitleCase.Of(_subathonTimer, English),
            new[] { new ConfigConflict(_subathonTimer.Name, storedAuthor, _subathonTimer.OwnerId) },
            canKeep
        );

    // A dialog waits for an answer in a loop of its own, so the picture is taken from that loop, and then the dialog is
    // closed. It closes also when the picture fails, else the run would wait for it for good. The error is thrown after.
    private async Task TakeWindowAsync(string imagePath, Action<IConfigDialogs, ConfigFormViewModel> show)
    {
        ConfigFormViewModel form = NewForm(_subathonTimer);
        ConfigWindow window = ShowWindow(form, _dark ?? true, _dialogWindowHeight);
        try
        {
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            var background = (Brush)window.FindResource("ApplicationBackgroundBrush");
            var taken = new TaskCompletionSource<bool>();
            _ = window.Dispatcher.BeginInvoke(
                new Func<Task>(async () =>
                {
                    try
                    {
                        await SettleAsync();
                        Save(WindowImages.RenderWindow(window, background), imagePath);
                        taken.SetResult(true);
                    }
                    catch (Exception exception)
                    {
                        taken.SetException(exception);
                    }
                    finally
                    {
                        VisualTree.Descendants(window).OfType<ContentDialog>().FirstOrDefault()?.Hide();
                    }
                })
            );
            show(window.CreateDialogs(new UiLocalizer(_culture)), form);
            await taken.Task;
        }
        finally
        {
            window.Close();
        }
    }

    private static async Task SettleAsync()
    {
        await Task.Delay(_settleTime);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
    }

    private static ContentControl FormContent(Window window)
    {
        object style = window.FindResource("FormContent");
        return VisualTree.Descendants(window).OfType<ContentControl>().First(control => control.Style == style);
    }

    // Opens the first pop-up of the fields: the list of a choice, or the drop-down of a multiple choice or of a date.
    private static void Open(FrameworkElement content)
    {
        var elements = VisualTree.Descendants(content).ToList();
        if (elements.OfType<ComboBox>().FirstOrDefault() is { } choice)
        {
            choice.IsDropDownOpen = true;
            return;
        }

        // The calendar marks today. Without the mark, the screenshot is the same on every day.
        foreach (DateDropDown date in elements.OfType<DateDropDown>())
        {
            ((System.Windows.Controls.Calendar)date.Dropdown.DropContent!).IsTodayHighlighted = false;
        }

        elements.OfType<DropDownBox>().First().IsOpen = true;
    }

    // The image path has folders with "/", like the links in the wiki.
    private void Save(BitmapSource bitmap, string imagePath)
    {
        string target = Path.Combine(_folder, imagePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using FileStream file = File.Create(target);
        encoder.Save(file);
    }
}
