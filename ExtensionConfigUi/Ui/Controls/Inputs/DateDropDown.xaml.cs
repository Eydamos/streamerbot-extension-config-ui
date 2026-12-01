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

    private void OnDayChosen(object sender, SelectionChangedEventArgs e)
    {
        Dropdown.IsOpen = false;
    }
}
