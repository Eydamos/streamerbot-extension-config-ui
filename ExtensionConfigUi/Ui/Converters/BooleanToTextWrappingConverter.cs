using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Converters;

/// <summary>A text box wraps its lines if it has several lines, and scrolls sideways if it has one.</summary>
internal sealed class BooleanToTextWrappingConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? TextWrapping.Wrap : TextWrapping.NoWrap;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
