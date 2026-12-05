using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Storage.Host;

namespace ExtensionConfigUi.Sandbox.Samples;

/// <summary>
/// A config that the sandbox can open: a name for the list, the way to build it and the variables that are there before the
/// first start, for example the data of another extension.
/// </summary>
internal sealed class Sample
{
    public Sample(string name, Func<ConfigDefinition> build, Action<IVariableStore>? stored = null)
    {
        Name = name;
        Build = build;
        Stored = stored ?? (_ => { });
    }

    public string Name { get; }

    public Func<ConfigDefinition> Build { get; }

    /// <summary>Writes the variables that are there before the first start of the sample.</summary>
    public Action<IVariableStore> Stored { get; }
}
