using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;

namespace ExtensionConfigUi.Tests.ViewModels;

/// <summary>Short ways to set up the tests of the view models.</summary>
internal static class ViewModelTestData
{
    public static UiLocalizer English => new(CultureInfo.GetCultureInfo("en-US"));

    public static UiLocalizer German => new(CultureInfo.GetCultureInfo("de-DE"));

    /// <summary>The field of the form with the key. It fails if there is no such field or it has another type.</summary>
    public static T Field<T>(ConfigFormViewModel form, string key)
        where T : FieldViewModel => (T)form.Fields.Single(field => field.Key == key);

    /// <summary>Records the names of the properties that a view model reports as changed.</summary>
    public static List<string> RecordChanges(INotifyPropertyChanged source)
    {
        var names = new List<string>();
        source.PropertyChanged += (_, e) => names.Add(e.PropertyName ?? string.Empty);
        return names;
    }
}
