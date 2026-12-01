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
}
