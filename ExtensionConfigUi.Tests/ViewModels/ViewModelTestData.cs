using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using ExtensionConfigUi.Text.Ui;

namespace ExtensionConfigUi.Tests.ViewModels;

/// <summary>Short ways to set up the tests of the view models.</summary>
internal static class ViewModelTestData
{
    public static UiLocalizer English => new(CultureInfo.GetCultureInfo("en-US"));

    public static UiLocalizer German => new(CultureInfo.GetCultureInfo("de-DE"));

    /// <summary>Records the names of the properties that a view model reports as changed.</summary>
    public static List<string> RecordChanges(INotifyPropertyChanged source)
    {
        var names = new List<string>();
        source.PropertyChanged += (_, e) => names.Add(e.PropertyName ?? string.Empty);
        return names;
    }
}
