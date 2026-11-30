using System;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>The part of the schema that a node kind reads: the properties of its object and where it is.</summary>
internal sealed class NodeSource
{
    public NodeSource(SchemaNodeParser parser, SchemaProps props, string key, string path)
    {
        Parser = parser;
        Props = props;
        Key = key;
        Path = path;
    }

    public SchemaNodeParser Parser { get; }

    public SchemaProps Props { get; }

    public string Key { get; }

    public string Path { get; }
}

/// <summary>What every field has in the schema: a label, a help text and (except for a bool) if it is required.</summary>
internal sealed class FieldHead
{
    public FieldHead(LocalizedText label, LocalizedText? help, bool required)
    {
        Label = label;
        Help = help;
        Required = required;
    }

    public LocalizedText Label { get; }

    public LocalizedText? Help { get; }

    public bool Required { get; }
}

/// <summary>
/// Everything the schema JSON needs to know about one type of node: its name in the file, how to write it and how to
/// read it. The writer looks a kind up by the class of the node, the parser by the name, so a new node type needs one
/// entry in <see cref="SchemaNodeKinds"/> and nothing else in the schema code.
/// </summary>
internal abstract class SchemaNodeKind
{
    protected SchemaNodeKind(string typeName, Type nodeType)
    {
        TypeName = typeName;
        NodeType = nodeType;
    }

    /// <summary>The value of <c>type</c> in the file, for example <c>integer</c>.</summary>
    public string TypeName { get; }

    public Type NodeType { get; }

    /// <summary>Writes the properties of the node. The <c>key</c> and the <c>type</c> are already written.</summary>
    public abstract void Write(JObject obj, Node node);

    public abstract Node Parse(NodeSource source);

    /// <summary>A page or a group: it has its own properties.</summary>
    public static SchemaNodeKind Structure<TNode>(
        string typeName,
        Action<JObject, TNode> write,
        Func<NodeSource, TNode> parse
    )
        where TNode : Node => new Kind<TNode>(typeName, write, parse);

    /// <summary>
    /// A field. The label and the help text are written and read for it, and so is <c>required</c> unless
    /// <paramref name="hasRequired"/> is false (a bool always has a value).
    /// </summary>
    public static SchemaNodeKind Field<TField>(
        string typeName,
        Action<JObject, TField> write,
        Func<NodeSource, FieldHead, TField> parse,
        bool hasRequired = true
    )
        where TField : FieldNode =>
        new Kind<TField>(
            typeName,
            (obj, field) =>
            {
                obj.AddText(SchemaKeys.Label, field.Label);
                obj.AddText(SchemaKeys.Help, field.Help);
                if (hasRequired)
                {
                    obj[SchemaKeys.Required] = field.Required;
                }

                write(obj, field);
            },
            source =>
            {
                SchemaProps props = source.Props;
                LocalizedText label = props.RequiredText(SchemaKeys.Label);
                LocalizedText? help = props.OptionalText(SchemaKeys.Help);
                // A field is required unless the schema says otherwise.
                bool required = !hasRequired || (props.OptionalBool(SchemaKeys.Required) ?? true);
                return parse(source, new FieldHead(label, help, required));
            }
        );

    private sealed class Kind<TNode> : SchemaNodeKind
        where TNode : Node
    {
        private readonly Action<JObject, TNode> _write;
        private readonly Func<NodeSource, TNode> _parse;

        public Kind(string typeName, Action<JObject, TNode> write, Func<NodeSource, TNode> parse)
            : base(typeName, typeof(TNode))
        {
            _write = write;
            _parse = parse;
        }

        public override void Write(JObject obj, Node node) => _write(obj, (TNode)node);

        public override Node Parse(NodeSource source) => _parse(source);
    }
}
