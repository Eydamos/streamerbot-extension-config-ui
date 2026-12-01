using System;
using System.Windows;
using System.Windows.Controls;

namespace ExtensionConfigUi.Ui.Controls.Inputs;

/// <summary>A day that the user chooses in a calendar. <see cref="Text"/> is what the closed field shows.</summary>
internal sealed partial class DateDropDown : UserControl
{
    public static readonly DependencyProperty DateProperty = DependencyProperty.Register(
        nameof(Date),
        typeof(DateTime?),
        typeof(DateDropDown),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnDateChanged)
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

    // The calendar is the content of the drop-down. It has no name of its own, because it is in the name scope of the drop-down.
    private Calendar DayCalendar => (Calendar)Dropdown.DropContent!;

    private static void OnDateChanged(DependencyObject box, DependencyPropertyChangedEventArgs e)
    {
        Calendar calendar = ((DateDropDown)box).DayCalendar;
        calendar.SelectedDate = (DateTime?)e.NewValue;
        calendar.DisplayDate = (DateTime?)e.NewValue ?? DateTime.Today;
    }

    private void OnDayChosen(object sender, SelectionChangedEventArgs e)
    {
        if (DayCalendar.SelectedDate is { } day)
        {
            Date = day;
        }

        Dropdown.IsOpen = false;
    }
}
