using System.Collections.Generic;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Model.Fields;

/// <summary>A field whose value has an optional default, an optional minimum and an optional maximum.</summary>
/// <typeparam name="T">The type of the value.</typeparam>
internal abstract class RangeFieldNode<T> : FieldNode
    where T : struct
{
    protected RangeFieldNode(
        string key,
        LocalizedText label,
        LocalizedText? help,
        bool required,
        T? defaultValue,
        T? min,
        T? max
    )
        : base(key, label, help, required)
    {
        Default = defaultValue;
        Min = min;
        Max = max;
    }

    public T? Default { get; }

    public T? Min { get; }

    public T? Max { get; }

    /// <summary>The default, the minimum and the maximum with their names, for messages and for rules that check all three.</summary>
    public IReadOnlyList<(string Name, T? Value)> Bounds() =>
        new[] { ("default", Default), ("minimum", Min), ("maximum", Max) };
}
