using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Library;
using NUnit.Framework;
using Wpf.Ui.Controls;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using TextBlock = System.Windows.Controls.TextBlock;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>Opens the window that replaces the form without a WPF application, like Streamer.bot does.</summary>
[TestFixture]
public class MessageWindowSmokeTests
{
    [Test]
    public void LibraryTooOld_ShowsTheVersionsAndTheLink_AndTheButtonClosesIt()
    {
        OnWindowThread(() =>
        {
            List<string> errors = ListenForBindingErrors();
            var window = new MessageWindow(MessageViewModel.LibraryTooOld(English, "0.4.0", "1.2.0"), dark: null);
            window.Show();
            window.UpdateLayout();

            string[] texts = VisibleTexts(window);
            Assert.That(window.Title, Is.EqualTo("Update needed"));
            Assert.That(texts, Does.Contain("Installed version: 0.4.0").And.Contain("Required version: 1.2.0"));
            HyperlinkButton link = Descendants<HyperlinkButton>(window).Single();
            Assert.That(link.Visibility, Is.EqualTo(Visibility.Visible));
            Assert.That(link.NavigateUri, Is.EqualTo(MessageViewModel.DownloadAddress));
            Assert.That(Descendants<SymbolIcon>(window).Single().Symbol, Is.EqualTo(SymbolRegular.Warning24));
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));

            CloseWithTheButton(window);
        });
    }

    [Test]
    public void Failed_ShowsTheReasonWithoutALink_AndTheButtonClosesIt()
    {
        OnWindowThread(() =>
        {
            List<string> errors = ListenForBindingErrors();
            var window = new MessageWindow(
                MessageViewModel.Failed(English, "Reading the stored config failed: No."),
                dark: null
            );
            window.Show();
            window.UpdateLayout();

            Assert.That(window.Title, Is.EqualTo("The configuration could not be opened"));
            Assert.That(VisibleTexts(window), Does.Contain("Details: Reading the stored config failed: No."));
            Assert.That(
                Descendants<HyperlinkButton>(window).Single().Visibility,
                Is.EqualTo(Visibility.Collapsed),
                "an error has no link"
            );
            Assert.That(Descendants<SymbolIcon>(window).Single().Symbol, Is.EqualTo(SymbolRegular.ErrorCircle24));
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));

            CloseWithTheButton(window);
        });
    }

    private static string[] VisibleTexts(MessageWindow window) =>
        Descendants<TextBlock>(window)
            .Where(block => block.Visibility == Visibility.Visible)
            .Select(block => block.Text)
            .ToArray();

    private static void CloseWithTheButton(MessageWindow window)
    {
        Button close = Descendants<Button>(window).Single(button => button.IsCancel);
        close.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        Assert.That(window.IsVisible, Is.False);
    }
}
