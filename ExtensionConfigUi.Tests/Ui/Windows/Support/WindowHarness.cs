using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Converters;
using ExtensionConfigUi.Ui.Support;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using Wpf.Ui.Controls;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using Button = System.Windows.Controls.Button;

namespace ExtensionConfigUi.Tests.Ui.Windows.Support;

/// <summary>
/// Helps the tests that open the window: they run it the way the library does in Streamer.bot, on a thread of its own and
/// without a WPF application, look at what is shown and listen for wrong bindings.
/// </summary>
internal static class WindowHarness
{
    /// <summary>
    /// Runs the action on a new STA thread and waits for it. The thread of a window has no synchronization context until its
    /// first message loop. Waiting for a dialog needs one, so the thread sets it first.
    /// </summary>
    public static void OnWindowThread(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                SynchronizationContext.SetSynchronizationContext(
                    new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher)
                );
                action();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.That(thread.Join(TimeSpan.FromSeconds(60)), Is.True, "the window thread did not finish");
        if (failure is not null)
        {
            throw new AssertionException("The window failed: " + failure, failure);
        }
    }

    /// <summary>A form with the fields of <see cref="ValuesTestData"/>, with their defaults and without actions.</summary>
    public static ConfigFormViewModel NewForm() =>
        FormLoader.Load(
            ValuesTestData.Description,
            new ConfigStorage(new FakeVariableStore()).Read(ValuesTestData.Description),
            StartValues.Defaults,
            English,
            () => { },
            () => { }
        );

    /// <summary>Opens the config window with the form and lays it out.</summary>
    public static ConfigWindow ShowWindow(ConfigFormViewModel form)
    {
        var window = new ConfigWindow(dark: null);
        window.ShowForm(form);
        window.Show();
        window.UpdateLayout();
        return window;
    }

    /// <summary>
    /// Lets the window work for a time: animations run and the layout catches up. Some controls of Wpf.Ui show their content
    /// only at the end of an animation, which <see cref="UIElement.UpdateLayout"/> alone does not run.
    /// </summary>
    public static void Pump(UIElement window, TimeSpan time)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = time };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
        window.UpdateLayout();
    }

    /// <summary>
    /// Waits until a dialog of the window shows the button with the text, and presses it through the automation of WPF, as a
    /// screen reader does. The list gets the texts of the buttons that the dialog showed.
    /// </summary>
    public static List<string> Press(Window window, string text)
    {
        var shown = new List<string>();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        int tries = 0;
        timer.Tick += (_, _) =>
        {
            Button[] visible = Descendants<ContentDialog>(window)
                .SelectMany(Descendants<Button>)
                .Where(button => button.IsVisible)
                .ToArray();
            Button? target = visible.FirstOrDefault(button => Equals(button.Content, text));
            if (target is null && ++tries < 100)
            {
                return;
            }

            timer.Stop();
            shown.AddRange(visible.Select(button => button.Content as string ?? string.Empty));
            Assert.That(target, Is.Not.Null, "the dialog shows the button " + text);
            var invoke = (IInvokeProvider)new ButtonAutomationPeer(target!).GetPattern(PatternInterface.Invoke);
            invoke.Invoke();
        };
        timer.Start();
        return shown;
    }

    /// <summary>All elements of the type below the root in the visual tree, in the order of the tree.</summary>
    public static IEnumerable<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject => VisualTree.Descendants(root).OfType<T>();

    /// <summary>True if the element is hidden while the value of its visibility binding is missing (null or an empty text).</summary>
    public static bool HidesIfEmpty(UIElement element) =>
        BindingOperations.GetBinding(element, UIElement.VisibilityProperty)?.Converter is EmptyToCollapsedConverter;

    /// <summary>The name that a screen reader reads for an element.</summary>
    public static string SpokenName(UIElement element) =>
        (
            UIElementAutomationPeer.FromElement(element) ?? UIElementAutomationPeer.CreatePeerForElement(element)
        )?.GetName() ?? string.Empty;

    /// <summary>
    /// The visible elements that the Tab key reaches but that have no name for a screen reader, as "type in view model". A
    /// frame that takes the focus is in the list too, because it has no name either.
    /// </summary>
    public static string[] NamelessInputs(DependencyObject root) =>
        Descendants<Control>(root)
            .Where(control => control.IsVisible && control.Focusable && control.IsTabStop)
            .Where(control => SpokenName(control).Length == 0)
            .Select(control => control.GetType().Name + " in " + (control.DataContext?.GetType().Name ?? "-"))
            .ToArray();

    /// <summary>
    /// Starts to collect the wrong bindings. A wrong binding does not throw, WPF writes it to the trace. The list fills while
    /// the window is built.
    /// </summary>
    public static List<string> ListenForBindingErrors()
    {
        var errors = new BindingErrors();
        PresentationTraceSources.DataBindingSource.Listeners.Add(errors);
        PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;
        return errors.Messages;
    }

    private sealed class BindingErrors : TraceListener
    {
        public List<string> Messages { get; } = new();

        public override void Write(string? message) => Messages.Add(message ?? string.Empty);

        public override void WriteLine(string? message) => Messages.Add(message ?? string.Empty);
    }
}
