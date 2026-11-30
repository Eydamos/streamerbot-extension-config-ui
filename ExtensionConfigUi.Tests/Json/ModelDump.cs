using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Tests.Json;

/// <summary>
/// Writes a description as text, property by property, so two descriptions can be compared by their text. Done by
/// reflection on purpose: a property that is added to the model later is compared without touching this class.
/// </summary>
internal static class ModelDump
{
    public static string Of(ConfigDescription description)
    {
        var builder = new StringBuilder();
        Dump(description, builder, 0);
        return builder.ToString();
    }

    private static void Dump(object? value, StringBuilder builder, int indent)
    {
        string pad = new string(' ', indent * 2);
        switch (value)
        {
            case null:
                builder.AppendLine(pad + "null");
                break;
            case string text:
                builder.AppendLine(pad + "\"" + text + "\"");
                break;
            case DateTime date:
                builder.AppendLine(pad + date.Ticks + " " + date.Kind);
                break;
            case SemanticVersion version:
                builder.AppendLine(pad + version);
                break;
            case decimal number:
                // 1m and 1.0m are the same number, only the written scale differs, so the trailing zeros are dropped.
                builder.AppendLine(
                    pad + (number / 1.0000000000000000000000000000m).ToString(CultureInfo.InvariantCulture)
                );
                break;
            case IFormattable formattable:
                builder.AppendLine(pad + formattable.ToString(null, CultureInfo.InvariantCulture));
                break;
            case bool flag:
                builder.AppendLine(pad + flag);
                break;
            case LocalizedText localized:
                builder.AppendLine(pad + "LocalizedText");
                foreach (LocalizedEntry entry in localized.Entries)
                {
                    builder.AppendLine(
                        pad + "  " + entry.Culture + " (" + entry.IsCultureValid + ") = \"" + entry.Text + "\""
                    );
                }

                break;
            case IEnumerable items:
                builder.AppendLine(pad + "[");
                foreach (object? item in items)
                {
                    Dump(item, builder, indent + 1);
                }

                builder.AppendLine(pad + "]");
                break;
            default:
                builder.AppendLine(pad + value.GetType().Name);
                foreach (
                    PropertyInfo property in value
                        .GetType()
                        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(property => property.GetIndexParameters().Length == 0)
                        .OrderBy(property => property.Name, StringComparer.Ordinal)
                )
                {
                    builder.AppendLine(pad + "  ." + property.Name);
                    Dump(property.GetValue(value), builder, indent + 2);
                }

                break;
        }
    }
}
