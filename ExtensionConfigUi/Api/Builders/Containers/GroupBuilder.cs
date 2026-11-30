using System;
using System.Linq;
using ExtensionConfigUi.Api.Builders.Support;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Api.Builders.Containers;

/// <summary>
/// Describes a group of fields that can be collapsed and can have an on/off switch. A group holds only fields, it has
/// no methods to add pages or other groups.
/// </summary>
public sealed class GroupBuilder : FieldContainerBuilder<GroupBuilder>
{
    private readonly TextRecorder _title = new();
    private readonly TextRecorder _help = new();
    private readonly SetOnce<bool> _expanded = new(nameof(Expanded));
    private readonly SetOnce<SwitchSettings> _switch = new(nameof(Switch));

    internal GroupBuilder() { }

    /// <summary>Sets the English title.</summary>
    public GroupBuilder Title(string text)
    {
        _title.Add(null, text);
        return this;
    }

    /// <summary>Sets the title for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public GroupBuilder Title(string culture, string text)
    {
        _title.Add(Guard.NotNull(culture, nameof(culture)), text);
        return this;
    }

    /// <summary>Sets the English help text, shown under the group header.</summary>
    public GroupBuilder Help(string text)
    {
        _help.Add(null, text);
        return this;
    }

    /// <summary>Sets the help text for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public GroupBuilder Help(string culture, string text)
    {
        _help.Add(Guard.NotNull(culture, nameof(culture)), text);
        return this;
    }

    /// <summary>Opens the group when the window starts. Without this call it is collapsed.</summary>
    public GroupBuilder Expanded()
    {
        _expanded.Set(true);
        return this;
    }

    /// <summary>Adds an on/off switch to the group header. When it is off, the fields of the group are inactive.</summary>
    /// <param name="key">The key of the switch: lowercase letters, digits and underscores, starting with a letter.</param>
    /// <param name="defaultOn">Whether the switch is on at the start. It is off unless this is true.</param>
    public GroupBuilder Switch(string key, bool defaultOn = false)
    {
        NameRules.EnsureValidKey(key);
        _switch.Set(new SwitchSettings(key, defaultOn));
        return this;
    }

    internal GroupNode Build(string key, BuildContext context)
    {
        RepeatedSetters.Report(new SetOnceBase[] { _expanded, _switch }, key, context);

        LocalizedText title = _title.ToText();
        BoolFieldNode? groupSwitch = _switch.HasValue
            ? new BoolFieldNode(_switch.Value!.Key, title, null, _switch.Value.DefaultOn, false)
            : null;

        return new GroupNode(
            key,
            title,
            _help.ToTextOrNull(),
            _expanded.HasValue,
            groupSwitch,
            BuildEntries(context).Cast<FieldNode>()
        );
    }

    private sealed class SwitchSettings
    {
        public SwitchSettings(string key, bool defaultOn)
        {
            Key = key;
            DefaultOn = defaultOn;
        }

        public string Key { get; }

        public bool DefaultOn { get; }
    }
}
