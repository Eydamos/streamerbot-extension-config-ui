using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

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

    public static readonly DependencyProperty MinProperty = DependencyProperty.Register(
        nameof(Min),
        typeof(DateTime?),
        typeof(DateDropDown),
        new PropertyMetadata(null, OnRangeChanged)
    );

    public static readonly DependencyProperty MaxProperty = DependencyProperty.Register(
        nameof(Max),
        typeof(DateTime?),
        typeof(DateDropDown),
        new PropertyMetadata(null, OnRangeChanged)
    );

    private const double _otherMonthOpacity = 0.55;
    private const double _blockedOpacity = 0.3;

    private bool _dayStyleSet;

    public DateDropDown()
    {
        InitializeComponent();
        DayCalendar.AddHandler(PreviewMouseLeftButtonUpEvent, new MouseButtonEventHandler(OnMouseUpInCalendar), true);
        DayCalendar.PreviewKeyDown += OnKeyInCalendar;
    }

    public DateTime? Date
    {
        get => (DateTime?)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }

    /// <summary>The first day the user can choose. Earlier days are shown dimmed and cannot be chosen.</summary>
    public DateTime? Min
    {
        get => (DateTime?)GetValue(MinProperty);
        set => SetValue(MinProperty, value);
    }

    /// <summary>The last day the user can choose.</summary>
    public DateTime? Max
    {
        get => (DateTime?)GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // The calendar is the content of the drop-down. It has no name of its own, because it is in the name scope of the drop-down.
    private Calendar DayCalendar => (Calendar)Dropdown.DropContent!;

    private static void OnDateChanged(DependencyObject box, DependencyPropertyChangedEventArgs e) =>
        ((DateDropDown)box).ShowDate((DateTime?)e.NewValue);

    private static void OnRangeChanged(DependencyObject box, DependencyPropertyChangedEventArgs e)
    {
        var dropDown = (DateDropDown)box;
        Calendar calendar = dropDown.DayCalendar;

        // The calendar throws if a blocked day is chosen, so the choice is cleared first and set again afterwards.
        calendar.SelectedDate = null;
        calendar.BlackoutDates.Clear();
        if (dropDown.Min is { } min && min > DateTime.MinValue)
        {
            calendar.BlackoutDates.Add(new CalendarDateRange(DateTime.MinValue, min.AddDays(-1)));
        }

        if (dropDown.Max is { } max && max < DateTime.MaxValue)
        {
            calendar.BlackoutDates.Add(new CalendarDateRange(max.AddDays(1), DateTime.MaxValue));
        }

        dropDown.ShowDate(dropDown.Date);
    }

    // The days outside the range stay visible but dimmed, and the user cannot choose them. A stored day can be outside the range, for
    // example after the author narrowed it. The field shows it (and its error), the calendar opens at its month without a choice.
    private void ShowDate(DateTime? date)
    {
        Calendar calendar = DayCalendar;
        bool blocked = date.HasValue && calendar.BlackoutDates.Contains(date.Value);
        calendar.SelectedDate = blocked ? null : date;
        calendar.DisplayDate = date ?? DateTime.Today;
    }

    // The days of the month before and after are dimmed, and the days that the range does not allow even more. The template of the
    // theme draws the text with its own brush, so the buttons are dimmed with their opacity. A blocked day does not react to the mouse.
    // The style builds on the style that the theme sets at the calendar, so the buttons keep their look.
    private void OnCalendarLoaded(object sender, RoutedEventArgs e)
    {
        var calendar = (Calendar)sender;
        if (_dayStyleSet)
        {
            return;
        }

        _dayStyleSet = true;
        var style = new Style(typeof(CalendarDayButton), calendar.CalendarDayButtonStyle);
        var inactive = new Trigger { Property = CalendarDayButton.IsInactiveProperty, Value = true };
        inactive.Setters.Add(new Setter(OpacityProperty, _otherMonthOpacity));
        var blackedOut = new Trigger { Property = CalendarDayButton.IsBlackedOutProperty, Value = true };
        blackedOut.Setters.Add(new Setter(OpacityProperty, _blockedOpacity));
        blackedOut.Setters.Add(new Setter(IsHitTestVisibleProperty, false));
        style.Triggers.Add(inactive);
        style.Triggers.Add(blackedOut);
        calendar.CalendarDayButtonStyle = style;
    }

    private void OnDayChosen(object sender, SelectionChangedEventArgs e)
    {
        if (DayCalendar.SelectedDate is { } day)
        {
            Date = day;
        }
    }

    // The calendar closes on a click on a day, or on Enter or Space. A change of the day alone does not close it, because the
    // arrow keys change the day too.
    private void OnMouseUpInCalendar(object sender, MouseButtonEventArgs e)
    {
        if (IsInDayButton(e.OriginalSource as DependencyObject))
        {
            Dropdown.Close();
        }
    }

    private void OnKeyInCalendar(object sender, KeyEventArgs e)
    {
        if (e.Key is Key.Enter or Key.Space && IsInDayButton(e.OriginalSource as DependencyObject))
        {
            e.Handled = true;
            Dropdown.Close();
        }
    }

    private static bool IsInDayButton(DependencyObject? element)
    {
        while (element is Visual)
        {
            if (element is CalendarDayButton)
            {
                return true;
            }

            element = VisualTreeHelper.GetParent(element);
        }

        return false;
    }
}
