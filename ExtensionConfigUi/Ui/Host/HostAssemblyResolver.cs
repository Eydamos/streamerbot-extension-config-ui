using System;
using System.IO;
using System.Reflection;
using ExtensionConfigUi.Host;

namespace ExtensionConfigUi.Ui.Host;

/// <summary>
/// Loads the Wpf.Ui assemblies from the folder of Streamer.bot while the windows are open. Streamer.bot ships them, but the
/// domain of an action may not look in its folder. Only these assemblies are resolved, and only until the resolver is
/// disposed.
/// </summary>
internal sealed class HostAssemblyResolver : IDisposable
{
    private static readonly string[] _assemblies = { "Wpf.Ui", "Wpf.Ui.Abstractions" };

    public HostAssemblyResolver() => AppDomain.CurrentDomain.AssemblyResolve += Resolve;

    public void Dispose() => AppDomain.CurrentDomain.AssemblyResolve -= Resolve;

    private Assembly? Resolve(object? sender, ResolveEventArgs args)
    {
        // Most requests are for other assemblies, so the cheap check comes first. The folder is only looked up when needed.
        if (!args.Name.StartsWith("Wpf.Ui", StringComparison.Ordinal))
        {
            return null;
        }

        string? name = new AssemblyName(args.Name).Name;
        string? folder = HostFolder.Find();
        if (folder is null || name is null || Array.IndexOf(_assemblies, name) < 0)
        {
            return null;
        }

        string file = Path.Combine(folder, name + ".dll");
        return File.Exists(file) ? Assembly.LoadFrom(file) : null;
    }
}
