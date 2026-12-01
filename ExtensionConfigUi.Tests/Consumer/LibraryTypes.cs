using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>The public types of the library that an author sees.</summary>
internal static class LibraryTypes
{
    // The WPF compiler adds a public helper type for the XAML of the config window (GeneratedInternalTypeHelper). The library
    // does not make it, an author never uses it, and it is only used when WPF reads the XAML. It is not part of the API.
    private const string _generatedByWpf = "XamlGeneratedNamespace";

    public static IEnumerable<Type> Exported(Assembly library) =>
        library.GetExportedTypes().Where(type => type.Namespace != _generatedByWpf);
}
