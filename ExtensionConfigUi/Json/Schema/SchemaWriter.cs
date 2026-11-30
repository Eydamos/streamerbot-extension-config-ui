using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Common;
using ExtensionConfigUi.Model.Containers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>
/// Writes a description as the compact schema JSON: the metadata first, then the tree <c>nodes</c> in display order.
/// Everything that is not set is left out and a flag is only written when it is true, the reader knows the same
/// defaults. Texts are objects from the language to the text, in the order of the description.
/// </summary>
internal static class SchemaWriter
{
    public static string Write(ConfigDescription description)
    {
        Guard.NotNull(description, nameof(description));
        var obj = new JObject
        {
            [JsonMeta.FormatKey] = FormatVersion.CurrentText,
            [JsonMeta.VersionKey] = description.Version.ToString(),
            [JsonMeta.AuthorKey] = description.OwnerId,
            [SchemaKeys.Name] = description.Name,
        };
        obj.AddText(SchemaKeys.Title, description.Title);
        if (description.RequiredLibrary is not null)
        {
            obj[SchemaKeys.RequiredLibrary] = description.RequiredLibrary.ToString();
        }

        obj[SchemaKeys.Nodes] = ToArray(description.Root);
        return obj.ToString(Formatting.None);
    }

    public static JArray ToArray(IEnumerable<Node> nodes)
    {
        var array = new JArray();
        foreach (Node node in nodes)
        {
            array.Add(ToObject(node));
        }

        return array;
    }

    private static JObject ToObject(Node node)
    {
        SchemaNodeKind kind = SchemaNodeKinds.For(node);
        var obj = new JObject { [SchemaKeys.Key] = node.Key, [SchemaKeys.Type] = kind.TypeName };
        kind.Write(obj, node);
        return obj;
    }
}
