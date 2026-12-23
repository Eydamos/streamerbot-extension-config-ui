using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Host;
using ExtensionConfigUi.Text.Ui;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Ui;

/// <summary>
/// The window code is not measured by the tests of the coverage, because it cannot be unit-tested. This is only fair if it holds
/// no logic. A cheap guard: a type in the namespace Ui must not use the storage, the variables or the values. All of that
/// belongs to the view models and the flow, where it is tested.
/// </summary>
[TestFixture]
public class UiBoundaryTests
{
    private static readonly Type[] _forbidden = { typeof(ConfigStorage), typeof(IVariableStore), typeof(ConfigValues) };

    private static IEnumerable<Type> UiTypes() =>
        typeof(UiLocalizer)
            .Assembly.GetTypes()
            .Where(type =>
                (type.Namespace ?? string.Empty).StartsWith("ExtensionConfigUi.Ui", StringComparison.Ordinal)
            );

    private static IEnumerable<Type> TypesUsedBy(Type type)
    {
        const BindingFlags all =
            BindingFlags.Public
            | BindingFlags.NonPublic
            | BindingFlags.Instance
            | BindingFlags.Static
            | BindingFlags.DeclaredOnly;
        foreach (FieldInfo field in type.GetFields(all))
        {
            yield return field.FieldType;
        }

        foreach (PropertyInfo property in type.GetProperties(all))
        {
            yield return property.PropertyType;
        }

        foreach (MethodBase method in type.GetMethods(all).Cast<MethodBase>().Concat(type.GetConstructors(all)))
        {
            foreach (ParameterInfo parameter in method.GetParameters())
            {
                yield return parameter.ParameterType;
            }

            if (method is MethodInfo info)
            {
                yield return info.ReturnType;
            }

            MethodBody? body = method.GetMethodBody();
            foreach (LocalVariableInfo local in body?.LocalVariables ?? new List<LocalVariableInfo>())
            {
                yield return local.LocalType;
            }
        }
    }

    [Test]
    public void TheNamespaceUi_HasTypes()
    {
        Assert.That(UiTypes().Any(), Is.True);
    }

    [Test]
    public void TypesInUi_DoNotUseTheStorageTheVariablesOrTheValues()
    {
        foreach (Type type in UiTypes())
        {
            IEnumerable<Type> used = TypesUsedBy(type).Where(_forbidden.Contains);

            Assert.That(used, Is.Empty, type.FullName + " holds logic that belongs to the view models or the flow");
        }
    }
}
