using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.Json.Schema;

/// <summary>The property names and type names of the schema JSON, shared by the writer and the reader.</summary>
internal static class SchemaKeys
{
    // Config.
    public const string Name = "name";
    public const string Title = "title";
    public const string RequiredLibrary = "requiredLibrary";
    public const string Nodes = "nodes";

    // Every node.
    public const string Key = "key";
    public const string Type = "type";
    public const string Children = "children";

    // Pages and groups.
    public const string Subtitle = "subtitle";
    public const string Icon = "icon";
    public const string Help = "help";
    public const string Expanded = "expanded";
    public const string Switch = "switch";
    public const string DefaultOn = "defaultOn";

    // Fields.
    public const string Label = "label";
    public const string Required = "required";
    public const string Default = "default";
    public const string Min = "min";
    public const string Max = "max";
    public const string Step = "step";
    public const string NoSlider = "noSlider";
    public const string Lines = "lines";
    public const string AsCheckbox = "asCheckbox";
    public const string AsList = "asList";
    public const string AllowDays = "allowDays";
    public const string MinSelected = "minSelected";
    public const string MaxSelected = "maxSelected";
    public const string Options = "options";
    public const string Value = "value";

    // Node types.
    public const string TypePage = "page";
    public const string TypeGroup = "group";
    public const string TypeText = "text";
    public const string TypeInteger = "integer";
    public const string TypeDecimal = "decimal";
    public const string TypeBool = "bool";
    public const string TypeChoice = "choice";
    public const string TypeMultiChoice = "multichoice";
    public const string TypeTime = "time";
    public const string TypeDate = "date";
    public const string TypeDateTime = "datetime";
    public const string TypeDuration = "duration";
}
