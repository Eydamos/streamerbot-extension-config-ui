using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api.Builders.Containers;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Api;

/// <summary>
/// Describes a config: its fields, pages and groups, texts in several languages, its version and the library version it
/// needs. Start with <see cref="Create"/> and finish with <see cref="Build"/>.
/// </summary>
public sealed class ConfigBuilder : FieldContainerBuilder<ConfigBuilder>
{
    private const string _defaultVersion = "1.0.0";

    private readonly string _author;
    private readonly string _name;
    private readonly TextRecorder _title = new();
    private readonly SetOnce<string> _version = new(nameof(Version));
    private readonly SetOnce<string> _requireLibrary = new(nameof(RequireLibrary));

    private ConfigBuilder(string author, string name)
    {
        _author = author;
        _name = name;
    }

    /// <summary>Starts the description of a config.</summary>
    /// <param name="author">
    /// Your name: lowercase letters, digits and underscores, starting with a letter, at most 64 characters.
    /// </param>
    /// <param name="name">
    /// The name of the config, also the name of the global variable that stores it. Same rules as the author name. It must
    /// not end with <c>_schema</c> or <c>_backup</c>.
    /// </param>
    /// <exception cref="ConfigDefinitionException">The author or the name breaks the naming rules.</exception>
    public static ConfigBuilder Create(string author, string name)
    {
        NameRules.EnsureValidAuthor(author);
        NameRules.EnsureValidConfigName(name);
        return new ConfigBuilder(author, name);
    }

    /// <summary>Sets the English title of the config, shown as the title of the window.</summary>
    public ConfigBuilder Title(string text)
    {
        _title.Add(null, text);
        return this;
    }

    /// <summary>Sets the title for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public ConfigBuilder Title(string culture, string text)
    {
        _title.Add(Guard.NotNull(culture, nameof(culture)), text);
        return this;
    }

    /// <summary>
    /// Sets the version of the config as a semantic version such as <c>1.2.0</c>. Raise it when you change the config.
    /// Without this call the version is <c>1.0.0</c>.
    /// </summary>
    public ConfigBuilder Version(string version)
    {
        _version.Set(Guard.NotNull(version, nameof(version)));
        return this;
    }

    /// <summary>Requires at least this version of the library, as a semantic version such as <c>1.2.0</c>.</summary>
    public ConfigBuilder RequireLibrary(string version)
    {
        _requireLibrary.Set(Guard.NotNull(version, nameof(version)));
        return this;
    }

    /// <summary>Adds a page. A config has either pages or fields and groups, not both.</summary>
    /// <param name="key">The key of the page: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the page.</param>
    public ConfigBuilder Page(string key, Action<PageBuilder> configure) => AddPage(key, configure);

    /// <summary>Adds a group of fields.</summary>
    /// <param name="key">The key of the group: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the group.</param>
    public ConfigBuilder Group(string key, Action<GroupBuilder> configure) => AddGroup(key, configure);

    /// <summary>Creates the finished description.</summary>
    /// <exception cref="ConfigDefinitionException">The description has problems, the exception lists all of them.</exception>
    public ConfigDefinition Build()
    {
        var context = new BuildContext();
        List<Node> root = BuildEntries(context);
        SemanticVersion version = ParseVersion(
            _version.HasValue ? _version.Value! : _defaultVersion,
            ProblemCode.VersionInvalid,
            "version",
            context
        );
        SemanticVersion? required = _requireLibrary.HasValue
            ? ParseVersion(
                _requireLibrary.Value!,
                ProblemCode.RequiredLibraryInvalid,
                "required library version",
                context
            )
            : null;
        RepeatedSetters.Report(new SetOnceBase[] { _version, _requireLibrary }, null, context);

        // The description is built even when the builders found problems, so the validator can report its problems too.
        var description = new ConfigDescription(_author, _name, _title.ToTextOrNull(), version, required, root);
        DescriptionValidator.Validate(description, context);

        if (context.Problems.Count > 0)
        {
            throw new ConfigDefinitionException(context.Problems);
        }

        return new ConfigDefinition(description);
    }

    private static SemanticVersion ParseVersion(string text, ProblemCode code, string what, BuildContext context)
    {
        if (SemanticVersion.TryParse(text, out SemanticVersion version))
        {
            return version;
        }

        context.Add(code, null, "The " + what + " '" + text + "' is not a valid semantic version such as 1.2.0.");
        return version;
    }
}
