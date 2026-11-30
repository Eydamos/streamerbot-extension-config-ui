using ExtensionConfigUi.Json.Schema;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Tests.Json;

namespace ExtensionConfigUi.Tests.Storage;

/// <summary>The description, variable names and stored texts that the storage tests share.</summary>
internal static class StorageTestData
{
    public const string ValuesName = "demo";
    public const string SchemaName = "demo_schema";
    public const string OwnerId = "anna.demo";

    public static ConfigDescription Description => ValuesTestData.Description;

    /// <summary>The values text our own library writes (all defaults).</summary>
    public static string OurValues() => ValuesWriter.Write(ConfigValues.Defaults(Description));

    /// <summary>The schema text our own library writes.</summary>
    public static string OurSchema() => SchemaWriter.Write(Description);

    /// <summary>A values text with the given <c>$format</c> and <c>$author</c>.</summary>
    public static string Values(string format, string? author, string? version = "1.2.0")
    {
        string text = "{\"$format\":\"" + format + "\"";
        if (version is not null)
        {
            text += ",\"$version\":\"" + version + "\"";
        }

        if (author is not null)
        {
            text += ",\"$author\":\"" + author + "\"";
        }

        return text + ",\"greeting\":\"Hi\"}";
    }

    /// <summary>A store with our values and our schema.</summary>
    public static FakeVariableStore OurStore() =>
        new FakeVariableStore().With(ValuesName, OurValues()).With(SchemaName, OurSchema());
}
