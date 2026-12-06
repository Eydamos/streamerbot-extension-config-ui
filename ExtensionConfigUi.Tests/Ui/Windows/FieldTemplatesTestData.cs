using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Ui.Behaviors;
using ExtensionConfigUi.Ui.Controls.Inputs;
using ExtensionConfigUi.Ui.Windows;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Numbers;
using ExtensionConfigUi.ViewModels.Fields.Temporal;
using ExtensionConfigUi.ViewModels.Form;
using NUnit.Framework;
using Wpf.Ui.Controls;
using static ExtensionConfigUi.Tests.Ui.Windows.Support.WindowHarness;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;
using TextBlock = System.Windows.Controls.TextBlock;

namespace ExtensionConfigUi.Tests.Ui.Windows;

/// <summary>The window with one field of every type, for the tests of the templates of the fields.</summary>
internal static class FieldTemplatesTestData
{
    private static ConfigDefinition AllFieldTypes() =>
        ConfigBuilder
            .Create("anna", "all_types")
            .Text("name", f => f.Label("Text").Help("Help text.").Default("Anna"))
            .Text("notes", f => f.Label("Multiline").Multiline(4).Optional())
            .Integer("count", f => f.Label("Whole").Min(1).Max(100).Step(1).Default(10))
            .Integer("port", f => f.Label("No slider").Min(1).Max(65535).NoSlider().Default(8080))
            .Decimal("volume", f => f.Label("Decimal").Min(0).Max(1).Step(0.1m).Default(0.5m))
            .Bool("enabled", f => f.Label("Toggle").Default(true))
            .Bool("verbose", f => f.Label("Check box").AsCheckbox())
            .Choice("mode", f => f.Label("Choice").Option("a", "A").Option("b", "B").Optional())
            .MultiChoice("tags", f => f.Label("Multi").Option("a", "A").Option("b", "B").Default("a"))
            .MultiChoice("days", f =>
                f.Label("List")
                    .AsList()
                    .Option("a", "A")
                    .Option("b", "B")
                    .Option("c", "C")
                    .Option("d", "D")
                    .Option("e", "E")
                    .Option("f", "F")
                    .Option("g", "G")
                    .Option("h", "H")
                    .Optional()
            )
            .Time("start", f => f.Label("Time").Default(new TimeSpan(18, 30, 0)))
            .Date("day", f => f.Label("Date").Default(new DateTime(2026, 12, 24)))
            .DateTime("when", f => f.Label("Date and time").Default(new DateTime(2026, 12, 24, 18, 30, 0)))
            .Duration("cooldown", f => f.Label("Duration").AllowDays().Default(TimeSpan.FromMinutes(5)))
            .Build();

    public static (ConfigWindow Window, ConfigFormViewModel Form, List<string> Errors) Open()
    {
        List<string> errors = ListenForBindingErrors();
        ExtensionConfigUi.Model.Containers.ConfigDescription description = AllFieldTypes().Description;
        ConfigFormViewModel form = FormLoader.Load(
            description,
            new ConfigStorage(new FakeVariableStore()).Read(description),
            StartValues.Stored,
            English,
            () => { },
            () => { }
        );
        var window = new ConfigWindow(form, dark: null);
        window.Show();
        window.UpdateLayout();
        return (window, form, errors);
    }
}
