using System;

namespace ExtensionConfigUi.Internal;

/// <summary>Argument checks that net481 lacks (for example <c>ArgumentNullException.ThrowIfNull</c>).</summary>
internal static class Guard
{
    public static T NotNull<T>(T? value, string paramName)
        where T : class
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        return value;
    }
}
