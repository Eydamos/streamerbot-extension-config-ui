using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Model.Containers;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Model;

/// <summary>The model is shared between threads and callers, so no object may change after it is built.</summary>
[TestFixture]
public class ModelImmutabilityTests
{
    private static IEnumerable<Type> ModelTypes() =>
        typeof(ConfigDescription)
            .Assembly.GetTypes()
            .Where(type =>
                type.Namespace != null && type.Namespace.StartsWith("ExtensionConfigUi.Model", StringComparison.Ordinal)
            );

    [Test]
    public void ModelNamespace_ContainsTheExpectedTypes()
    {
        Assert.That(
            ModelTypes().Count(type => !type.IsAbstract),
            Is.GreaterThanOrEqualTo(14),
            "The checks below only mean something if they find the model types"
        );
    }

    [Test]
    public void ModelTypes_AreInternal()
    {
        Assert.That(ModelTypes().Where(type => type.IsPublic), Is.Empty);
    }

    [Test]
    public void ModelTypes_HaveNoPropertySetters()
    {
        var writable = ModelTypes()
            .SelectMany(type =>
                type.GetProperties(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static
                )
            )
            .Where(property => property.GetSetMethod(nonPublic: true) is not null)
            .Select(property => property.DeclaringType!.Name + "." + property.Name)
            .ToList();

        Assert.That(writable, Is.Empty, string.Join(", ", writable));
    }

    [Test]
    public void ModelTypes_HaveOnlyReadonlyFields()
    {
        var mutable = ModelTypes()
            .SelectMany(type =>
                type.GetFields(
                    BindingFlags.Public
                        | BindingFlags.NonPublic
                        | BindingFlags.Instance
                        | BindingFlags.Static
                        | BindingFlags.DeclaredOnly
                )
            )
            .Where(field => !field.IsInitOnly && !field.IsLiteral)
            .Select(field => field.DeclaringType!.Name + "." + field.Name)
            .ToList();

        // The lookup dictionary of ConfigDescription is a readonly field that is filled once in the constructor.
        Assert.That(mutable, Is.Empty, string.Join(", ", mutable));
    }
}
