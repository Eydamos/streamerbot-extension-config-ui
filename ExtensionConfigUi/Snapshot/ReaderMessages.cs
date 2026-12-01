using System;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Snapshot;

/// <summary>The texts of the exceptions and warnings of the reader, in English.</summary>
internal static class ReaderMessages
{
    public static string WrongType(FieldNode field, string kind, Type requested) =>
        "The field '" + field.Key + "' is a " + kind + " field, it cannot be read as " + requested.Name + ".";

    public static string DoesNotFit(FieldNode field, object value, Type requested) =>
        "The value " + value + " of the field '" + field.Key + "' does not fit into " + requested.Name + ".";

    public static string NotWhole(FieldNode field, object value, Type requested) =>
        "The value "
        + value
        + " of the field '"
        + field.Key
        + "' is not a whole number, "
        + requested.Name
        + " needs one.";

    public static string NotFound(string name) =>
        "The config '" + name + "' is not set up. Run the setup action of the extension.";

    public static string SchemaUnusable(string name, string reason, bool libraryTooOld) =>
        "The stored schema of the config '"
        + name
        + "' cannot be used. "
        + reason
        + (libraryTooOld ? " Update the library." : "");

    public static string ValuesTooNew(string name) =>
        "The stored values of the config '" + name + "' need a newer version of the library. Update the library.";

    public static string UnknownKey(string name, string key) =>
        "The config '"
        + name
        + "' has no field '"
        + key
        + "'. If the extension was updated, run its setup action again.";

    public static string EmptyValue(string key) =>
        "The field '" + key + "' is empty. Use a fallback, TryGet or GetOrNull to read an empty field.";

    public static string NoValues(string name) =>
        "The variable '" + name + "' has no values yet, the defaults are used.";

    public static string RequiredFieldEmpty(string key) =>
        "The required field '" + key + "' has no value and no default yet.";
}
