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
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Sandbox.Hosting;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Ui.Controls.Inputs;
using ExtensionConfigUi.Ui.Support;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;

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

    // The time that the window and a pop-up need to show completely, including their animations.
    private static readonly TimeSpan _settleTime = TimeSpan.FromMilliseconds(500);

    // The height of a screenshot of the whole window. It is lower than the height of the window in Streamer.bot, because the
    // examples are small.
    private const double _windowHeight = 560;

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
