using System;
using ExtensionConfigUi.Api;

namespace ExtensionConfigUi.Sandbox.Samples;

/// <summary>A config that the sandbox can open: a name for the list and the way to build it.</summary>
internal sealed class Sample
{
    public Sample(string name, Func<ConfigDefinition> build)
    {
        Name = name;
        Build = build;
    }

    public string Name { get; }

    public Func<ConfigDefinition> Build { get; }
}
