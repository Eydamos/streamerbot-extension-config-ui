using System;
using System.Globalization;
using System.Windows.Data;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Converters;

/// <summary>
/// Finds the Wpf.Ui symbol of a page. The author can give the full name (<c>Globe24</c>) or the name without the size
/// (<c>Globe</c>). A name that the symbols do not have gives the empty symbol, so the page shows no symbol.
/// </summary>
internal sealed class SymbolNameConverter : IValueConverter
{
    private static readonly string[] _sizes = { "", "24", "20" };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string name)
        {
            foreach (string size in _sizes)
            {
                if (Enum.TryParse(name + size, ignoreCase: true, out SymbolRegular symbol))
                {
                    return symbol;
                }
            }
        }

        return SymbolRegular.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
