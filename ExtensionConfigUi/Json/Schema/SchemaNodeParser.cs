using System.Collections.Generic;
using ExtensionConfigUi.Model.Containers;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>
/// Builds the nodes of a description from the <c>nodes</c> tree of the schema. It only builds, it does not judge the
/// rules of a description (levels of pages, empty groups, limits and so on), the validator does that afterwards. Keys
/// have to match the naming rules right away, like in the builder.
/// </summary>
internal sealed class SchemaNodeParser
{
    public SchemaNodeParser(bool newerMinor)
    {
        NewerMinor = newerMinor;
    }

    /// <summary>True if the schema was written with a newer minor format, an unknown part is then explained with that.</summary>
    public bool NewerMinor { get; }

    public List<Node> ParseNodes(JArray array, string path) => SchemaProps.Map(array, path, ParseNode);

    private Node ParseNode(JToken token, string path)
    {
        if (token is not JObject obj)
        {
            throw SchemaProps.Unreadable(path, "must be an object.");
        }

        var props = new SchemaProps(obj, path, NewerMinor);
        string key = props.RequiredKey();
        string type = props.RequiredString(SchemaKeys.Type);
        SchemaNodeKind kind = SchemaNodeKinds.ByName(type)
            ?? throw props.Unknown(path + "." + SchemaKeys.Type, "type '" + type + "'");
        Node node = kind.Parse(new NodeSource(this, props, key, path));
        props.Done();
        return node;
    }
}
