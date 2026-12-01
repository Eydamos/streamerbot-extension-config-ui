using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Snapshot;

/// <summary>
/// Turns a stored value into the type that the author asks for. Each field type allows a fixed set of target types.
/// Numbers convert only without loss: into a range that fits, and a decimal into a whole number type only if it has no
/// fraction.
/// </summary>
internal static class ValueConverter
{
    private static readonly Type[] _wholeTypes =
    {
        typeof(long),
        typeof(int),
        typeof(short),
        typeof(byte),
        typeof(sbyte),
        typeof(ulong),
        typeof(uint),
        typeof(ushort),
    };

    private static readonly Type[] _fractionTypes = { typeof(decimal), typeof(double), typeof(float) };
    private static readonly Type[] _numberTypes = _wholeTypes.Concat(_fractionTypes).ToArray();

    private static readonly Dictionary<Type, FieldKind> _kinds = new()
    {
        [typeof(IntegerFieldNode)] = new("integer", _numberTypes),
        [typeof(DecimalFieldNode)] = new("decimal", _numberTypes),
        [typeof(BoolFieldNode)] = new("bool", typeof(bool)),
        [typeof(TextFieldNode)] = new("text", typeof(string)),
        [typeof(ChoiceFieldNode)] = new("choice", typeof(string)),
        [typeof(MultiChoiceFieldNode)] = new("multiple choice", typeof(string[])),
        [typeof(TimeFieldNode)] = new("time", typeof(TimeSpan)),
        [typeof(DurationFieldNode)] = new("duration", typeof(TimeSpan)),
        [typeof(DateFieldNode)] = new("date", typeof(DateTime)),
        [typeof(DateTimeFieldNode)] = new("date and time", typeof(DateTime)),
    };

    /// <summary>Checks that the field can be read as <typeparamref name="T"/>, whatever its value is.</summary>
    /// <exception cref="ConfigTypeException">The field type does not allow <typeparamref name="T"/>.</exception>
    public static void EnsureReadableAs<T>(FieldNode field) => EnsureReadableAs(field, typeof(T));

    /// <inheritdoc cref="EnsureReadableAs{T}"/>
    public static void EnsureReadableAs(FieldNode field, Type requested)
    {
        FieldKind kind = KindOf(field);
        if (!kind.Targets.Contains(requested))
        {
            throw new ConfigTypeException(ReaderMessages.WrongType(field, kind.Name, requested));
        }
    }

    /// <summary>Converts a value that is not empty. It checks the type like <see cref="EnsureReadableAs{T}"/>.</summary>
    /// <exception cref="ConfigTypeException">
    /// The field type does not allow <typeparamref name="T"/>, or the value does not fit into it without loss.
    /// </exception>
    public static T Convert<T>(FieldNode field, object value)
    {
        EnsureReadableAs<T>(field);
        return value switch
        {
            long or decimal => ConvertNumber<T>(field, value),
            IReadOnlyList<string> list => (T)(object)list.ToArray(),
            _ => (T)value,
        };
    }

    private static T ConvertNumber<T>(FieldNode field, object value)
    {
        Type target = typeof(T);
        if (value is decimal number && _wholeTypes.Contains(target) && number != decimal.Truncate(number))
        {
            throw new ConfigTypeException(ReaderMessages.NotWhole(field, value, target));
        }

        try
        {
            return (T)System.Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
        }
        catch (OverflowException)
        {
            throw new ConfigTypeException(ReaderMessages.DoesNotFit(field, value, target));
        }
    }

    private static FieldKind KindOf(FieldNode field) =>
        _kinds.TryGetValue(field.GetType(), out FieldKind? kind)
            ? kind
            : throw new ArgumentException("Unknown field type " + field.GetType().Name + ".", nameof(field));

    private sealed class FieldKind
    {
        public FieldKind(string name, params Type[] targets)
        {
            Name = name;
            Targets = targets;
        }

        public string Name { get; }

        public Type[] Targets { get; }
    }
}
