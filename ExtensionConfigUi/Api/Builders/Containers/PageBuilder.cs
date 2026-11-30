using System;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.Api.Builders.Containers;

/// <summary>Describes a page of the navigation. A page holds pages (a folder) or fields and groups.</summary>
public sealed class PageBuilder : FieldContainerBuilder<PageBuilder>
{
    private readonly TextRecorder _title = new();
    private readonly TextRecorder _subtitle = new();
    private readonly SetOnce<string> _icon = new(nameof(Icon));

    internal PageBuilder() { }

    /// <summary>Sets the English title.</summary>
    public PageBuilder Title(string text)
    {
        _title.Add(null, text);
        return this;
    }

    /// <summary>Sets the title for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public PageBuilder Title(string culture, string text)
    {
        _title.Add(Guard.NotNull(culture, nameof(culture)), text);
        return this;
    }

    /// <summary>Sets the English subtitle. Only pages inside a folder have one.</summary>
    public PageBuilder Subtitle(string text)
    {
        _subtitle.Add(null, text);
        return this;
    }

    /// <summary>Sets the subtitle for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public PageBuilder Subtitle(string culture, string text)
    {
        _subtitle.Add(Guard.NotNull(culture, nameof(culture)), text);
        return this;
    }

    /// <summary>Sets the name of a Wpf.Ui symbol that is shown next to the page. The name is not checked.</summary>
    public PageBuilder Icon(string name)
    {
        _icon.Set(Guard.NotNull(name, nameof(name)));
        return this;
    }

    /// <summary>Adds a page inside this page, which makes this page a folder.</summary>
    /// <param name="key">The key of the page: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the page.</param>
    public PageBuilder Page(string key, Action<PageBuilder> configure) => AddPage(key, configure);

    /// <summary>Adds a group of fields to this page.</summary>
    /// <param name="key">The key of the group: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="configure">Describes the group.</param>
    public PageBuilder Group(string key, Action<GroupBuilder> configure) => AddGroup(key, configure);

    internal PageNode Build(string key, BuildContext context)
    {
        RepeatedSetters.Report(new SetOnceBase[] { _icon }, key, context);

        return new PageNode(key, _title.ToText(), _subtitle.ToTextOrNull(), _icon.Value, BuildEntries(context));
    }
}
