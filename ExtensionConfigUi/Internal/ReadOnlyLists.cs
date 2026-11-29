using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ExtensionConfigUi.Internal;

/// <summary>Makes read-only copies of lists, so a model object never shares a list with its creator.</summary>
internal static class ReadOnlyLists
{
    public static IReadOnlyList<T> Copy<T>(IEnumerable<T> items) =>
        new ReadOnlyCollection<T>(Guard.NotNull(items, nameof(items)).ToList());
}
