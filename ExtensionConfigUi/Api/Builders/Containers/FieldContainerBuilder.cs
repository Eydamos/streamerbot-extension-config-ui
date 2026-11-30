using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using ExtensionConfigUi.Api.Builders.Fields;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Api.Builders.Containers;

/// <summary>
/// The part of a builder that holds fields: the config itself, a page or a group. Every method describes one field with
/// a key and a lambda, and returns the builder so the calls can be chained.
/// </summary>
/// <typeparam name="TSelf">The concrete builder, so the methods can be chained.</typeparam>
public abstract class FieldContainerBuilder<TSelf>
    where TSelf : FieldContainerBuilder<TSelf>
{
    private readonly List<Func<BuildContext, Node>> _entries = new();

    internal FieldContainerBuilder() { }

    /// <summary>Adds a text field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf Text(string key, Action<TextFieldBuilder> configure)
    {
        var builder = new TextFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a whole number field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    [SuppressMessage(
        "Naming",
        "CA1720:Identifiers should not contain type names",
        Justification = "The name is part of the planned builder language, it does not refer to a type."
    )]
    public TSelf Integer(string key, Action<IntegerFieldBuilder> configure)
    {
        var builder = new IntegerFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a decimal number field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    [SuppressMessage(
        "Naming",
        "CA1720:Identifiers should not contain type names",
        Justification = "The name is part of the planned builder language, it does not refer to a type."
    )]
    public TSelf Decimal(string key, Action<DecimalFieldBuilder> configure)
    {
        var builder = new DecimalFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a yes/no field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf Bool(string key, Action<BoolFieldBuilder> configure)
    {
        var builder = new BoolFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a field where one option out of a list is chosen.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf Choice(string key, Action<ChoiceFieldBuilder> configure)
    {
        var builder = new ChoiceFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a field where several options out of a list are chosen.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf MultiChoice(string key, Action<MultiChoiceFieldBuilder> configure)
    {
        var builder = new MultiChoiceFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a time of day field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf Time(string key, Action<TimeFieldBuilder> configure)
    {
        var builder = new TimeFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a date field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf Date(string key, Action<DateFieldBuilder> configure)
    {
        var builder = new DateFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a date and time field.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf DateTime(string key, Action<DateTimeFieldBuilder> configure)
    {
        var builder = new DateTimeFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a field for a length of time.</summary>
    /// <param name="key">The key of the field: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the field.</param>
    public TSelf Duration(string key, Action<DurationFieldBuilder> configure)
    {
        var builder = new DurationFieldBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a page. Used by the config and by pages, not by groups.</summary>
    internal TSelf AddPage(string key, Action<PageBuilder> configure)
    {
        var builder = new PageBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Adds a group. Used by the config and by pages, not by groups.</summary>
    internal TSelf AddGroup(string key, Action<GroupBuilder> configure)
    {
        var builder = new GroupBuilder();
        return AddField(key, configure, builder, context => builder.Build(key, context));
    }

    /// <summary>Creates the nodes in the order the author added them. Called by Build().</summary>
    internal List<Node> BuildEntries(BuildContext context) => _entries.Select(entry => entry(context)).ToList();

    // The key is checked before the lambda runs, so a wrong key is reported at the line that wrote it.
    private TSelf AddField<TBuilder>(
        string key,
        Action<TBuilder> configure,
        TBuilder builder,
        Func<BuildContext, Node> create
    )
    {
        NameRules.EnsureValidKey(key);
        Guard.NotNull(configure, nameof(configure))(builder);
        _entries.Add(create);
        return (TSelf)this;
    }
}
