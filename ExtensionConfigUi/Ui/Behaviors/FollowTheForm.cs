using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ExtensionConfigUi.Ui.Support;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;

namespace ExtensionConfigUi.Ui.Behaviors;

/// <summary>
/// Scrolls the form with what the user does: a page that was just selected starts at its top, and the first field with an
/// error comes into view after a save.
/// </summary>
internal static class FollowTheForm
{
    // The handlers of each scroll viewer, so they can be removed from the form again.
    private static readonly ConditionalWeakTable<ScrollViewer, Action> _detach = new();

    public static readonly DependencyProperty EnabledProperty = AttachedEnabled.Register(
        typeof(FollowTheForm),
        OnEnabledChanged
    );

    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject element, bool enabled)
    {
        if (element is not ScrollViewer scroller)
        {
            return;
        }

        scroller.DataContextChanged -= OnFormChanged;
        if (enabled)
        {
            scroller.DataContextChanged += OnFormChanged;
            Follow(scroller);
        }
    }

    private static void OnFormChanged(object sender, DependencyPropertyChangedEventArgs e) =>
        Follow((ScrollViewer)sender);

    private static void Follow(ScrollViewer scroller)
    {
        if (_detach.TryGetValue(scroller, out Action? detach))
        {
            detach();
            _detach.Remove(scroller);
        }

        if (scroller.DataContext is not ConfigFormViewModel form)
        {
            return;
        }

        PropertyChangedEventHandler onProperty = (_, e) =>
        {
            if (e.PropertyName == nameof(ConfigFormViewModel.SelectedPage))
            {
                scroller.ScrollToTop();
            }
        };
        Action<FieldViewModel> onError = field => ShowWhenOpen(scroller, field);

        form.PropertyChanged += onProperty;
        form.FirstErrorShown += onError;
        _detach.Add(scroller, () =>
        {
            form.PropertyChanged -= onProperty;
            form.FirstErrorShown -= onError;
        });
    }

    // The page and the group of the field are built only after they were opened, and a group opens with an animation. So
    // the field is looked for after that time.
    // shortcut: a fixed wait, listen for the end of the animation if Wpf.Ui makes it longer.
    private static void ShowWhenOpen(ScrollViewer scroller, FieldViewModel field)
    {
        var timer = new DispatcherTimer(DispatcherPriority.Background, scroller.Dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(400),
        };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Show(scroller, field);
        };
        timer.Start();
    }

    private static void Show(ScrollViewer scroller, FieldViewModel field) =>
        VisualTree
            .Descendants(scroller)
            .OfType<FrameworkElement>()
            .FirstOrDefault(element => element.DataContext == field)
            ?.BringIntoView();
}
