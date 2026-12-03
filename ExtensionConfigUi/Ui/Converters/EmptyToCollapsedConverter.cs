using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ExtensionConfigUi.Ui.Converters;

/// <summary>
/// Hides an element while its value is missing: <c>null</c> or an empty text. The templates use it for the help text, the error,
/// the subtitle, the symbol of a page and the switch of a group, so no empty line or empty space is left.
/// </summary>
internal sealed class EmptyToCollapsedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is null || value is string { Length: 0 } ? Visibility.Collapsed : Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
