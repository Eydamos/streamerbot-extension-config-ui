using System;
using System.Globalization;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Converters;

/// <summary>
/// The height that fits a number of lines of text. A multiline text box grows with its text up to this height, then its
/// scroll viewer shows a scroll bar. A text box of one line has no limit.
/// </summary>
internal sealed class LinesToHeightConverter : IValueConverter
{
    // The height of one line of the default font and the space for the border and the padding.
    private const double _lineHeight = 21;
    private const double _padding = 14;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is int lines and > 1 ? (lines * _lineHeight) + _padding : double.PositiveInfinity;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
