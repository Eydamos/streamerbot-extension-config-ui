namespace ExtensionConfigUi.Json.Schema;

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
