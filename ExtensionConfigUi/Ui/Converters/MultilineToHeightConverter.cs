using System;
using System.Globalization;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Converters;

/// <summary>A text box of one line is as high as the other inputs and the button for emptying a field. A multiline text box has its own height.</summary>
internal sealed class MultilineToHeightConverter : IValueConverter
{
    private const double _oneLineHeight = 32;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? double.NaN : _oneLineHeight;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
