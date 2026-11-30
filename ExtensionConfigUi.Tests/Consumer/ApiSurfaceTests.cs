using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>Freezes the public surface of the library: a new public type has to be added here on purpose.</summary>
[TestFixture]
public class ApiSurfaceTests
{
    private static readonly string[] _expectedPublicTypes =
    {
        "ExtensionConfigUi.Api.Builders.BoolFieldBuilder",
        "ExtensionConfigUi.Api.Builders.ChoiceFieldBuilder",
        "ExtensionConfigUi.Api.Builders.DateFieldBuilder",
        "ExtensionConfigUi.Api.Builders.DateTimeFieldBuilder",
        "ExtensionConfigUi.Api.Builders.DecimalFieldBuilder",
        "ExtensionConfigUi.Api.Builders.DurationFieldBuilder",
        "ExtensionConfigUi.Api.Builders.FieldBuilder`1",
        "ExtensionConfigUi.Api.Builders.FieldContainerBuilder`1",
        "ExtensionConfigUi.Api.Builders.GroupBuilder",
        "ExtensionConfigUi.Api.Builders.IntegerFieldBuilder",
        "ExtensionConfigUi.Api.Builders.MultiChoiceFieldBuilder",
        "ExtensionConfigUi.Api.Builders.NumberFieldBuilder`2",
        "ExtensionConfigUi.Api.Builders.OptionBuilder",
        "ExtensionConfigUi.Api.Builders.PageBuilder",
        "ExtensionConfigUi.Api.Builders.RangeFieldBuilder`2",
        "ExtensionConfigUi.Api.Builders.TextFieldBuilder",
        "ExtensionConfigUi.Api.Builders.TimeFieldBuilder",
        "ExtensionConfigUi.Api.Builders.ValueFieldBuilder`1",
        "ExtensionConfigUi.Api.ConfigBuilder",
        "ExtensionConfigUi.Api.ConfigDefinition",
        "ExtensionConfigUi.Api.ConfigDefinitionException",
        "ExtensionConfigUi.Api.ConfigException",
        "ExtensionConfigUi.Api.ConfigProblem",
        "ExtensionConfigUi.Api.ConfigWarning",
        "ExtensionConfigUi.Api.ConfigWarningCode",
    };

    private static Assembly Library => typeof(Guard).Assembly;

    [Test]
    public void PublicTypes_AreExactlyTheExpectedList()
    {
        string[] actual = Library
            .GetExportedTypes()
            .Select(type => type.FullName!)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.That(actual, Is.EqualTo(_expectedPublicTypes));
    }

    [Test]
    public void PublicTypes_AreNotInTheInternalNamespaces()
    {
        string[] internalNamespaces =
        {
            "ExtensionConfigUi.Model",
            "ExtensionConfigUi.Text",
            "ExtensionConfigUi.Validation",
            "ExtensionConfigUi.Internal",
        };

        var leaked = Library
            .GetExportedTypes()
            .Where(type => internalNamespaces.Contains(type.Namespace))
            .Select(type => type.FullName!)
            .ToList();

        Assert.That(leaked, Is.Empty, string.Join(", ", leaked));
    }

    [Test]
    public void PublicTypes_HaveNoPublicSettersAndNoPublicFields()
    {
        var violations = new List<string>();
        foreach (Type type in Library.GetExportedTypes())
        {
            const BindingFlags flags =
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            violations.AddRange(
                type.GetProperties(flags)
                    .Where(property => property.SetMethod is { IsPublic: true })
                    .Select(property => type.Name + "." + property.Name + " has a public setter")
            );
            if (!type.IsEnum)
            {
                violations.AddRange(
                    type.GetFields(flags).Select(field => type.Name + "." + field.Name + " is a public field")
                );
            }
        }

        Assert.That(violations, Is.Empty, string.Join(Environment.NewLine, violations));
    }

    [Test]
    public void BuilderBaseClasses_CannotBeInheritedFromOutsideTheLibrary()
    {
        foreach (
            Type type in Library.GetExportedTypes().Where(type => type.IsClass && type.IsAbstract && !type.IsSealed)
        )
        {
            bool hasVisibleConstructor = type.GetConstructors(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
                )
                .Any(constructor => constructor.IsPublic || constructor.IsFamily || constructor.IsFamilyOrAssembly);

            // The exceptions are meant to be caught only, they are no extension point either, but ConfigException is
            // allowed to have protected constructors for its own subclasses in the library.
            if (type.Name == nameof(ConfigException))
            {
                continue;
            }

            Assert.That(hasVisibleConstructor, Is.False, type.Name);
        }
    }
}
