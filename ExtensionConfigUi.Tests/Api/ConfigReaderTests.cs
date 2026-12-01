using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Tests.Json;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Tests.Storage.Host;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigReaderTests
{
    private static readonly string[] _justA = { "a" };

    private static ConfigReader Reader(FakeVariableStore? store = null, string? author = null) =>
        new(store ?? StorageTestData.OurStore(), "demo", author);

    private static ConfigReader ReaderWith(params (string Key, object? Value)[] changes)
    {
        var values = new System.Collections.Generic.Dictionary<string, object?>();
        foreach ((string key, object? value) in changes)
        {
            values[key] = value;
        }

        string text = ValuesWriter.Write(new ConfigValues(StorageTestData.Description, values));
        return Reader(StorageTestData.OurStore().With("demo", text));
    }

    [Test]
    public void Constructor_WithoutStore_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _ = new ConfigReader((ExtensionConfigUi.Storage.Host.IVariableStore)null!, "demo", null)
        );
    }

    [Test]
    public void Constructor_WithCph_ReadsThroughThePersistedVariables()
    {
        FakeVariableStore source = StorageTestData.OurStore();
        (IInlineInvokeProxy cph, CphProxy proxy) = CphProxy.Create(
            (method, arguments) => method == "GetGlobalVar" ? source.Get((string)arguments[0]!) : null
        );

        var reader = new ConfigReader(cph, "demo", "anna");

        Assert.That(reader.Get<string>("greeting"), Is.EqualTo("Hello"));
        Assert.That(
            proxy.Calls,
            Has.All.Matches<(string Method, object?[] Arguments)>(call => call.Method == "GetGlobalVar")
        );
    }

    [Test]
    public void Constructor_WithoutSchema_ThrowsNotFound()
    {
        Assert.Throws<ConfigNotFoundException>(() => Reader(new FakeVariableStore()));
    }

    [Test]
    public void Warnings_OfAConfigWithoutProblems_AreEmpty()
    {
        Assert.That(Reader().Warnings, Is.Empty);
    }

    [Test]
    public void Warnings_AreTheSameAsTheLoggedOnes()
    {
        FakeVariableStore store = new FakeVariableStore().With("demo_schema", StorageTestData.OurSchema());

        ConfigReader reader = Reader(store);

        Assert.That(reader.Warnings, Has.Count.EqualTo(1));
        Assert.That(reader.Warnings[0].Code, Is.EqualTo(ConfigWarningCode.MissingValues));
        Assert.That(store.Warnings, Has.Count.EqualTo(1));
    }

    [Test]
    public void Get_FieldWithADefault_ReturnsTheDefault()
    {
        Assert.That(Reader().Get<string>("greeting"), Is.EqualTo("Hello"));
        Assert.That(Reader().Get<int>("count"), Is.EqualTo(4));
        Assert.That(Reader().Get<decimal>("volume"), Is.EqualTo(0.5m));
        Assert.That(Reader().Get<bool>("enabled"), Is.True);
        Assert.That(Reader().Get<TimeSpan>("start"), Is.EqualTo(new TimeSpan(18, 30, 0)));
        Assert.That(Reader().Get<DateTime>("day"), Is.EqualTo(new DateTime(2026, 12, 24)));
        Assert.That(Reader().Get<string[]>("tags"), Is.EqualTo(_justA));
    }

    [Test]
    public void Get_StoredValue_ReturnsTheStoredValue()
    {
        ConfigReader reader = ReaderWith(("count", 8L), ("greeting", "Hi"));

        Assert.That(reader.Get<int>("count"), Is.EqualTo(8));
        Assert.That(reader.Get<double>("count"), Is.EqualTo(8d));
        Assert.That(reader.Get<string>("greeting"), Is.EqualTo("Hi"));
    }

    [Test]
    public void Get_EmptyField_ThrowsEmptyValueWithTheKey()
    {
        ConfigEmptyValueException exception = Assert.Throws<ConfigEmptyValueException>(() =>
            Reader().Get<string>("note")
        )!;

        Assert.That(exception.Message, Does.Contain("'note'"));
    }

    [Test]
    public void Get_UnknownKey_ThrowsKeyException()
    {
        Assert.Throws<ConfigKeyException>(() => Reader().Get<string>("missing"));
    }

    [Test]
    public void Get_WrongType_ThrowsTypeExceptionAlsoForAnEmptyField()
    {
        Assert.Throws<ConfigTypeException>(() => Reader().Get<int>("greeting"));
        Assert.Throws<ConfigTypeException>(() => Reader().Get<int>("note"));
    }

    [Test]
    public void Get_NumberThatDoesNotFit_ThrowsTypeException()
    {
        ConfigReader reader = ReaderWith(("volume", 2.5m), ("count", 3000000000L));

        Assert.Throws<ConfigTypeException>(() => reader.Get<int>("volume"));
        Assert.Throws<ConfigTypeException>(() => reader.Get<int>("count"));
    }

    [Test]
    public void GetWithFallback_ReturnsTheValueOrTheFallbackForAnEmptyField()
    {
        Assert.That(Reader().Get("count", 99), Is.EqualTo(4));
        Assert.That(Reader().Get("note", "none"), Is.EqualTo("none"));
    }

    [Test]
    public void GetWithFallback_UnknownKeyAndWrongType_StillThrow()
    {
        Assert.Throws<ConfigKeyException>(() => Reader().Get("missing", 1));
        Assert.Throws<ConfigTypeException>(() => Reader().Get("note", 1));
    }

    [Test]
    public void TryGet_ReturnsTrueWithTheValueOrFalseForAnEmptyField()
    {
        Assert.That(Reader().TryGet("count", out int count), Is.True);
        Assert.That(count, Is.EqualTo(4));
        Assert.That(Reader().TryGet("note", out string? note), Is.False);
        Assert.That(note, Is.Null);
    }

    [Test]
    public void TryGet_UnknownKeyAndWrongType_Throw()
    {
        Assert.Throws<ConfigKeyException>(() => Reader().TryGet("missing", out int _));
        Assert.Throws<ConfigTypeException>(() => Reader().TryGet("greeting", out int _));
    }

    [Test]
    public void GetOrNull_ReturnsTheValueOrNullForEveryValueType()
    {
        ConfigReader reader = Reader();

        Assert.That(reader.GetOrNull<int>("count"), Is.EqualTo(4));
        Assert.That(reader.GetOrNull<decimal>("precise"), Is.Null);
        Assert.That(reader.GetOrNull<DateTime>("when"), Is.Null);
        Assert.That(reader.GetOrNull<TimeSpan>("start"), Is.EqualTo(new TimeSpan(18, 30, 0)));
        Assert.That(reader.GetOrNull<bool>("enabled"), Is.True);
        Assert.That(reader.GetOrNull<int>("count") ?? 50, Is.EqualTo(4));
    }

    [Test]
    public void GetOrNull_UnknownKeyAndWrongType_Throw()
    {
        Assert.Throws<ConfigKeyException>(() => Reader().GetOrNull<int>("missing"));
        Assert.Throws<ConfigTypeException>(() => Reader().GetOrNull<int>("greeting"));
    }

    [Test]
    public void GetStringOrNull_TextAndChoice_ReturnTheValueOrNull()
    {
        ConfigReader reader = Reader();

        Assert.That(reader.GetStringOrNull("greeting"), Is.EqualTo("Hello"));
        Assert.That(reader.GetStringOrNull("mode"), Is.EqualTo("fast"));
        Assert.That(reader.GetStringOrNull("note"), Is.Null);
        Assert.That(reader.GetStringOrNull("plain"), Is.Null);
    }

    [Test]
    public void GetStringOrNull_OtherFieldTypes_Throw()
    {
        Assert.Throws<ConfigTypeException>(() => Reader().GetStringOrNull("count"));
        Assert.Throws<ConfigKeyException>(() => Reader().GetStringOrNull("missing"));
    }

    [Test]
    public void Get_MultipleChoiceWithoutSelection_IsAnEmptyArrayAndNotEmpty()
    {
        Assert.That(Reader().Get<string[]>("extras"), Is.Empty);
        Assert.That(Reader().TryGet("extras", out string[]? extras), Is.True);
        Assert.That(extras, Is.Empty);
    }

    [Test]
    public void Get_FieldInAGroupWhoseSwitchIsOff_IsEmptyButTheSwitchIsReadable()
    {
        ConfigReader reader = ReaderWith(("g_on", false), ("g_text", "Hi"));

        Assert.That(reader.Get<bool>("g_on"), Is.False);
        Assert.Throws<ConfigEmptyValueException>(() => reader.Get<string>("g_text"));
        Assert.That(reader.TryGet("g_text", out string? _), Is.False);
        Assert.That(reader.GetStringOrNull("g_text"), Is.Null);
        Assert.That(reader.Get("g_text", "fallback"), Is.EqualTo("fallback"));
    }

    [Test]
    public void Get_FieldInAGroupWhoseSwitchIsOn_ReturnsTheValue()
    {
        ConfigReader reader = ReaderWith(("g_on", true), ("g_text", "Hi"));

        Assert.That(reader.Get<string>("g_text"), Is.EqualTo("Hi"));
    }

    [Test]
    public void Reader_NeverWritesAndReadsEachVariableOnce()
    {
        FakeVariableStore store = StorageTestData.OurStore();
        ConfigReader reader = Reader(store);

        reader.Get<int>("count");
        reader.GetOrNull<int>("count");

        Assert.That(store.Writes(), Is.Empty);
        Assert.That(store.Log, Has.Count.EqualTo(2));
    }

    [Test]
    public void Reader_IsASnapshot_LaterChangesInTheStoreAreNotSeen()
    {
        FakeVariableStore store = StorageTestData.OurStore();
        ConfigReader reader = Reader(store);

        store.With("demo", ValuesTestData.Stored("\"count\":8"));

        Assert.That(reader.Get<int>("count"), Is.EqualTo(4));
    }
}
