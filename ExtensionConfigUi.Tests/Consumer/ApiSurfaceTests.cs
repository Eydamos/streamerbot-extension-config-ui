using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Builders.Containers;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Internal;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>Freezes the public surface of the library: a new public type has to be added here on purpose.</summary>
[TestFixture]
public class ApiSurfaceTests
{
    private static readonly string[] _expectedPublicTypes =
    {
        "ExtensionConfigUi.Api.Builders.Containers.FieldContainerBuilder`1",
        "ExtensionConfigUi.Api.Builders.Containers.GroupBuilder",
        "ExtensionConfigUi.Api.Builders.Containers.PageBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.BoolFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.ChoiceFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.DateFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.DateTimeFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.DecimalFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.DurationFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.FieldBuilder`1",
        "ExtensionConfigUi.Api.Builders.Fields.IntegerFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.MultiChoiceFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.NumberFieldBuilder`2",
        "ExtensionConfigUi.Api.Builders.Fields.OptionBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.RangeFieldBuilder`2",
        "ExtensionConfigUi.Api.Builders.Fields.TextFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.TimeFieldBuilder",
        "ExtensionConfigUi.Api.Builders.Fields.ValueFieldBuilder`1",
        "ExtensionConfigUi.Api.ConfigBuilder",
        "ExtensionConfigUi.Api.ConfigDefinition",
        "ExtensionConfigUi.Api.ConfigProblem",
        "ExtensionConfigUi.Api.ConfigReader",
        "ExtensionConfigUi.Api.ConfigUi",
        "ExtensionConfigUi.Api.ConfigWarning",
        "ExtensionConfigUi.Api.ConfigWarningCode",
        "ExtensionConfigUi.Api.Exceptions.ConfigDefinitionException",
        "ExtensionConfigUi.Api.Exceptions.ConfigEmptyValueException",
        "ExtensionConfigUi.Api.Exceptions.ConfigException",
        "ExtensionConfigUi.Api.Exceptions.ConfigKeyException",
        "ExtensionConfigUi.Api.Exceptions.ConfigNotFoundException",
        "ExtensionConfigUi.Api.Exceptions.ConfigTypeException",
        "ExtensionConfigUi.Api.Exceptions.ConfigUnreadableException",
        "ExtensionConfigUi.Api.Results.ConfigConflict",
        "ExtensionConfigUi.Api.Results.ConfigUiResult",
        "ExtensionConfigUi.Api.Results.ConfigUiStatus",
    };

    private static Assembly Library => typeof(Guard).Assembly;

    [Test]
    public void PublicTypes_AreExactlyTheExpectedList()
    {
        string[] actual = LibraryTypes
            .Exported(Library)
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
            "ExtensionConfigUi.Model.Fields",
            "ExtensionConfigUi.Model.Containers",
            "ExtensionConfigUi.Text",
            "ExtensionConfigUi.Validation",
            "ExtensionConfigUi.Internal",
        };

        var leaked = LibraryTypes
            .Exported(Library)
            .Where(type => internalNamespaces.Contains(type.Namespace))
            .Select(type => type.FullName!)
            .ToList();

        Assert.That(leaked, Is.Empty, string.Join(", ", leaked));
    }

    [Test]
    public void PublicTypes_HaveNoPublicSettersAndNoPublicFields()
    {
        var violations = new List<string>();
        foreach (Type type in LibraryTypes.Exported(Library))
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
            Type type in LibraryTypes.Exported(Library).Where(type => type.IsClass && type.IsAbstract && !type.IsSealed)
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
