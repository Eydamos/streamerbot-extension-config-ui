using System.Collections.Generic;
using System.Diagnostics;
using ExtensionConfigUi.Storage.Host;

namespace ExtensionConfigUi.Sandbox.Hosting;

/// <summary>The global variables of Streamer.bot, in memory. A saved config stays until the sandbox closes.</summary>
internal sealed class InMemoryVariableStore : IVariableStore
{
    private readonly Dictionary<string, string> _variables = new();

    public string? Get(string name) => _variables.TryGetValue(name, out string? value) ? value : null;

    public void Set(string name, string value) => _variables[name] = value;

    public void Unset(string name) => _variables.Remove(name);

    public void LogWarn(string message) => Debug.WriteLine(message);
}
