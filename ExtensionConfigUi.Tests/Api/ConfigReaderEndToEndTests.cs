using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Storage.Writing;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using NUnit.Framework;

namespace ExtensionConfigUi.Tests.Api;

/// <summary>What <c>ConfigStorage.Write</c> saves comes back through the reader, also with a German number format.</summary>
[TestFixture]
[SetCulture("de-DE")]
[SetUICulture("de-DE")]
public class ConfigReaderEndToEndTests
{
    [TestCaseSource(typeof(ValuesTestData), nameof(ValuesTestData.Examples))]
    public void ReadAfterWrite_EveryExample_ReturnsTheSavedValueOfEveryField(MethodInfo example)
    {
        ConfigDescription description = ((ConfigDefinition)example.Invoke(null, null)!).Description;
        var store = new FakeVariableStore();
        var values = ConfigValues.Defaults(description);
        WriteResult written = new ConfigStorage(store).Write(description, values, ConflictResolution.None);

        var reader = new ConfigReader(store, description.Name, description.Author);

        Assert.That(written.Status, Is.EqualTo(WriteStatus.Written));
        Assert.That(reader.Warnings.Select(warning => warning.Code), Is.Not.Contain(ConfigWarningCode.OwnerMismatch));
        foreach (FieldNode field in description.Fields().Where(field => !InInactiveGroup(description, values, field)))
        {
            Assert.That(ReadAny(reader, field), Is.EqualTo(Expected(field, values[field.Key])), field.Key);
        }
    }

    private static bool InInactiveGroup(ConfigDescription description, ConfigValues values, FieldNode field) =>
        description
            .AllNodes()
            .OfType<GroupNode>()
            .Any(group =>
                group.Switch is not null && !(bool)values[group.Switch.Key]! && group.Children.Contains(field)
            );

    // The multiple choice without a selection is an empty array for the reader, not an empty field.
    private static object? Expected(FieldNode field, object? stored) =>
        stored is IReadOnlyList<string> list ? list.ToArray()
        : stored is null && field is MultiChoiceFieldNode ? Array.Empty<string>()
        : stored;

    private static object? ReadAny(ConfigReader reader, FieldNode field) =>
        field switch
        {
            IntegerFieldNode => reader.GetOrNull<long>(field.Key),
            DecimalFieldNode => reader.GetOrNull<decimal>(field.Key),
            BoolFieldNode => reader.Get<bool>(field.Key),
            TextFieldNode or ChoiceFieldNode => reader.GetStringOrNull(field.Key),
            MultiChoiceFieldNode => reader.Get<string[]>(field.Key),
            TimeFieldNode or DurationFieldNode => reader.GetOrNull<TimeSpan>(field.Key),
            DateFieldNode or DateTimeFieldNode => reader.GetOrNull<DateTime>(field.Key),
            _ => throw new NotSupportedException(field.GetType().Name),
        };
}
