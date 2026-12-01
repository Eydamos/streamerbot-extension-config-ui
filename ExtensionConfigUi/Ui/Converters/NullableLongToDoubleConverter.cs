using System;
using System.Globalization;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Converters;

/// <summary>A <c>NumberBox</c> has a <c>double?</c>, the parts of a time have a <c>long?</c>. An empty box is <c>null</c> on both sides.</summary>
internal sealed class NullableLongToDoubleConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is long number ? (double?)number : null;

    public object? ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture) =>
        value is double number ? (long?)Math.Round(number) : null;
}
