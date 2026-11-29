using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Model;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json;

/// <summary>
/// Reads the schema JSON back into a description and checks it with the same rules the builder uses. It never throws:
/// everything that is wrong is a <see cref="SchemaReadResult"/> that says why. An unknown node type or property is
/// always a fault, the message then also says if the schema comes from a newer minor format.
/// </summary>
internal static class SchemaReader
{
    public static SchemaReadResult Read(string? text)
    {
        if (!JsonParsing.TryParseObject(text, out JObject obj, out string error))
        {
            return SchemaReadResult.Failure(
                SchemaReadStatus.Unreadable,
                "The stored schema is not a JSON object (" + error + ")."
            );
        }

        string? formatText = obj.TryGetValue(ValuesMeta.FormatKey, StringComparison.Ordinal, out JToken? token)
            ? (token.Type == JTokenType.String ? (string?)token : string.Empty)
            : null;
        FormatStatus format = FormatVersion.Check(formatText, out SemanticVersion formatVersion);
        switch (format)
        {
            case FormatStatus.NewerMajor:
                return SchemaReadResult.Failure(
                    SchemaReadStatus.NewerFormat,
                    "The stored schema has the format "
                        + formatVersion
                        + ", this library reads format "
                        + FormatVersion.CurrentText
                        + "."
                );
            case FormatStatus.Supported:
                break;
            default:
                return SchemaReadResult.Failure(
                    SchemaReadStatus.Unreadable,
                    "The stored schema has no readable '" + ValuesMeta.FormatKey + "'."
                );
        }

        try
        {
            return ReadDescription(obj, FormatVersion.IsNewerMinor(formatVersion));
        }
        catch (SchemaFormatException exception)
        {
            return SchemaReadResult.Failure(exception.Status, exception.Message);
        }
        catch (ConfigDefinitionException exception)
        {
            // A name or key that breaks the naming rules.
            return SchemaReadResult.Invalid(exception.Message, exception.Problems);
        }
    }

    private static SchemaReadResult ReadDescription(JObject obj, bool newerMinor)
    {
        var props = new SchemaProps(obj, "schema", newerMinor);
        props.RequiredString(ValuesMeta.FormatKey);
        SemanticVersion version = ParseVersion(
            props,
            props.RequiredString(ValuesMeta.VersionKey),
            ValuesMeta.VersionKey
        );
        string owner = props.RequiredString(ValuesMeta.AuthorKey);
        string name = props.RequiredString(SchemaKeys.Name);
        LocalizedText? title = props.OptionalText(SchemaKeys.Title);
        string? libraryText = props.OptionalString(SchemaKeys.RequiredLibrary);
        SemanticVersion? library = libraryText is null
            ? null
            : ParseVersion(props, libraryText, SchemaKeys.RequiredLibrary);
        JArray nodesArray = props.RequiredArray(SchemaKeys.Nodes);
        props.Done();

        // The owner is the author name and the config name, so the author name is what is left of it.
        int dot = owner.IndexOf('.');
        string author = dot < 0 ? owner : owner.Substring(0, dot);
        NameRules.EnsureValidAuthor(author);
        NameRules.EnsureValidConfigName(name);
        if (owner != author + "." + name)
        {
            throw new SchemaFormatException(
                SchemaReadStatus.Invalid,
                "schema: '"
                    + ValuesMeta.AuthorKey
                    + "' has to be the author name and the config name, like 'anna."
                    + name
                    + "'."
            );
        }

        List<Node> nodes = new SchemaNodeParser(newerMinor).ParseNodes(nodesArray, SchemaKeys.Nodes);
        var description = new ConfigDescription(author, name, title, version, library, nodes);
        IReadOnlyList<ConfigProblem> problems = DescriptionValidator.Validate(description);
        return problems.Count == 0
            ? SchemaReadResult.Success(description)
            : SchemaReadResult.Invalid(
                "The stored schema breaks "
                    + problems.Count
                    + " rule(s):\n"
                    + string.Join("\n", problems.Select(Describe)),
                problems
            );
    }

    private static SemanticVersion ParseVersion(SchemaProps props, string text, string name) =>
        SemanticVersion.TryParse(text, out SemanticVersion version)
            ? version
            : throw SchemaProps.Unreadable(props.Path + "." + name, "must be a semantic version such as 1.2.0.");

    private static string Describe(ConfigProblem problem) =>
        "- " + (problem.Key is null ? "" : "[" + problem.Key + "] ") + problem.Message;
}
