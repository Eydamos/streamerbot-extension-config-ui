using System.Collections.Generic;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>The node kinds that hold other nodes: pages and groups.</summary>
internal static class SchemaStructureKinds
{
    public static IEnumerable<SchemaNodeKind> All { get; } =
        new[]
        {
            SchemaNodeKind.Structure<PageNode>(SchemaKeys.TypePage, WritePage, ParsePage),
            SchemaNodeKind.Structure<GroupNode>(SchemaKeys.TypeGroup, WriteGroup, ParseGroup),
        };

    private static void WritePage(JObject obj, PageNode page)
    {
        obj.AddText(SchemaKeys.Title, page.Title);
        obj.AddText(SchemaKeys.Subtitle, page.Subtitle);
        obj.AddString(SchemaKeys.Icon, page.Icon);
        obj[SchemaKeys.Children] = SchemaWriter.ToArray(page.Children);
    }

    private static PageNode ParsePage(NodeSource source) =>
        new(
            source.Key,
            source.Props.RequiredText(SchemaKeys.Title),
            source.Props.OptionalText(SchemaKeys.Subtitle),
            source.Props.OptionalString(SchemaKeys.Icon),
            source.Parser.ParseNodes(
                source.Props.RequiredArray(SchemaKeys.Children),
                source.Path + "." + SchemaKeys.Children
            )
        );

    private static void WriteGroup(JObject obj, GroupNode group)
    {
        obj.AddText(SchemaKeys.Title, group.Title);
        obj.AddText(SchemaKeys.Help, group.Help);
        obj.AddFlag(SchemaKeys.Expanded, group.Expanded);
        if (group.Switch is not null)
        {
            var groupSwitch = new JObject { [SchemaKeys.Key] = group.Switch.Key };
            groupSwitch.AddFlag(SchemaKeys.DefaultOn, group.Switch.Default);
            obj[SchemaKeys.Switch] = groupSwitch;
        }

        obj[SchemaKeys.Children] = SchemaWriter.ToArray(group.Children);
    }

    private static GroupNode ParseGroup(NodeSource source)
    {
        SchemaProps props = source.Props;
        LocalizedText title = props.RequiredText(SchemaKeys.Title);
        LocalizedText? help = props.OptionalText(SchemaKeys.Help);
        bool expanded = props.Flag(SchemaKeys.Expanded);
        BoolFieldNode? groupSwitch = ParseSwitch(source, title);
        string childrenPath = source.Path + "." + SchemaKeys.Children;
        var children = new List<FieldNode>();
        foreach (Node child in source.Parser.ParseNodes(props.RequiredArray(SchemaKeys.Children), childrenPath))
        {
            children.Add(
                child as FieldNode
                    ?? throw new SchemaFormatException(
                        SchemaReadStatus.Invalid,
                        childrenPath + ": a group can only contain fields, '" + child.Key + "' is not a field."
                    )
            );
        }

        return new GroupNode(source.Key, title, help, expanded, groupSwitch, children);
    }

    // The switch is a bool field that has the title of its group as label, like the builder makes it.
    private static BoolFieldNode? ParseSwitch(NodeSource source, LocalizedText title)
    {
        JObject? obj = source.Props.OptionalObject(SchemaKeys.Switch);
        if (obj is null)
        {
            return null;
        }

        var props = new SchemaProps(obj, source.Path + "." + SchemaKeys.Switch, source.Parser.NewerMinor);
        string key = props.RequiredKey();
        bool defaultOn = props.Flag(SchemaKeys.DefaultOn);
        props.Done();
        return new BoolFieldNode(key, title, null, defaultOn, false);
    }
}
