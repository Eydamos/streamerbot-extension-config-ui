using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace ExtensionConfigUi.Ui.Controls.Inputs;

/// <summary>A day that the user chooses in a calendar. <see cref="Text"/> is what the closed field shows.</summary>
internal sealed partial class DateDropDown : UserControl
{
    public static readonly DependencyProperty DateProperty = DependencyProperty.Register(
        nameof(Date),
        typeof(DateTime?),
        typeof(DateDropDown),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)
    );

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(DateDropDown),
        new PropertyMetadata(string.Empty)
    );

    public DateDropDown()
    {
        InitializeComponent();
    }

    public DateTime? Date
    {
        get => (DateTime?)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // A calendar takes the mouse when a day is pressed. In a pop-up that closes the pop-up before the day is chosen, so the first click
    // does nothing. The capture is released, the pop-up closes when the day is chosen.
    private void OnCalendarGotMouseCapture(object sender, MouseEventArgs e)
    {
        if (e.OriginalSource is CalendarDayButton or CalendarItem)
        {
            ((UIElement)e.OriginalSource).ReleaseMouseCapture();
        }
    }

    private void OnDayChosen(object sender, SelectionChangedEventArgs e)
    {
        Dropdown.IsOpen = false;
    }
}
