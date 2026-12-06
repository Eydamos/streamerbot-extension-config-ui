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

/// <summary>Opens the window "the config could not be opened" without a WPF application, like Streamer.bot does.</summary>
[TestFixture]
public class ConfigErrorWindowSmokeTests
{
    [Test]
    public void TheWindow_ShowsTheReason_AndTheButtonClosesIt()
    {
        OnWindowThread(() =>
        {
            List<string> errors = ListenForBindingErrors();
            var window = new ConfigErrorWindow(
                new ConfigErrorViewModel(English, "Reading the stored config failed: No."),
                dark: null
            );
            window.Show();
            window.UpdateLayout();

            string[] texts = Descendants<TextBlock>(window).Select(block => block.Text).ToArray();
            Assert.That(window.Title, Is.EqualTo("The configuration could not be opened"));
            Assert.That(texts, Does.Contain("Details: Reading the stored config failed: No."));
            Assert.That(errors, Is.Empty, "binding errors: " + string.Join("\n", errors));

            Button close = Descendants<Button>(window).Single(button => button.IsCancel);
            close.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert.That(window.IsVisible, Is.False);
        });
    }
}
