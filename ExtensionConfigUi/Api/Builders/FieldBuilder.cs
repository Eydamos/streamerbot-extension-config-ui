using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Api.Builders;

/// <summary>The part every field builder has: a label and a help text in one or more languages.</summary>
/// <typeparam name="TSelf">The concrete builder, so the methods can be chained.</typeparam>
public abstract class FieldBuilder<TSelf>
    where TSelf : FieldBuilder<TSelf>
{
    private readonly TextRecorder _label = new();
    private readonly TextRecorder _help = new();
    private readonly List<SetOnceBase> _setOnce = new();

    internal FieldBuilder() { }

    /// <summary>Sets the English label.</summary>
    public TSelf Label(string text)
    {
        _label.Add(null, text);
        return This();
    }

    /// <summary>Sets the label for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public TSelf Label(string culture, string text)
    {
        _label.Add(Guard.NotNull(culture, nameof(culture)), text);
        return This();
    }

    /// <summary>Sets the English help text.</summary>
    public TSelf Help(string text)
    {
        _help.Add(null, text);
        return This();
    }

    /// <summary>Sets the help text for a language such as <c>de</c> or <c>de-CH</c>.</summary>
    public TSelf Help(string culture, string text)
    {
        _help.Add(Guard.NotNull(culture, nameof(culture)), text);
        return This();
    }

    internal LocalizedText LabelText() => _label.ToText();

    internal LocalizedText? HelpText() => _help.ToTextOrNull();

    /// <summary>Creates a setter value that Build() checks for being set more than once.</summary>
    internal SetOnce<T> Once<T>(string name)
    {
        var setOnce = new SetOnce<T>(name);
        _setOnce.Add(setOnce);
        return setOnce;
    }

    /// <summary>Reports every setter that was called more than once.</summary>
    internal void ReportRepeatedSetters(string key, BuildContext context)
    {
        foreach (SetOnceBase setOnce in _setOnce)
        {
            if (setOnce.Count > 1)
            {
                context.Add(
                    ProblemCode.SetTwice,
                    key,
                    "'" + setOnce.Name + "' was set " + setOnce.Count + " times, it can only be set once."
                );
            }
        }
    }

    private TSelf This() => (TSelf)this;
}
