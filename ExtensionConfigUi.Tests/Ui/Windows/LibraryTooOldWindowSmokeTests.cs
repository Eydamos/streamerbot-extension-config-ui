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

/// <summary>Opens the window "library too old" without a WPF application, like Streamer.bot does.</summary>
[TestFixture]
public class LibraryTooOldWindowSmokeTests
{
    [Test]
    public void TheWindow_ShowsTheVersionsAndTheLink_AndTheButtonClosesIt()
    {
        OnWindowThread(() =>
        {
            List<string> errors = ListenForBindingErrors();
            var window = new LibraryTooOldWindow(new LibraryTooOldViewModel(English, "0.4.0", "1.2.0"), dark: null);
            window.Show();
            window.UpdateLayout();

            string[] texts = Descendants<TextBlock>(window).Select(block => block.Text).ToArray();
            Assert.That(window.Title, Is.EqualTo("Update needed"));
            Assert.That(texts, Does.Contain("Installed version: 0.4.0").And.Contain("Required version: 1.2.0"));
            HyperlinkButton link = Descendants<HyperlinkButton>(window).Single();
            Assert.That(link.NavigateUri, Is.EqualTo(LibraryTooOldWindow.DownloadAddress));
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));

            Button close = Descendants<Button>(window).Single(button => button.IsCancel);
            close.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert.That(window.IsVisible, Is.False);
        });
    }
}
