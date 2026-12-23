using System;
using System.Collections.Generic;
using ExtensionConfigUi.Storage.Host;

namespace ExtensionConfigUi.Tests.Storage;

/// <summary>
/// An in-memory variable store for tests. It records every access in order and fails on request, so tests can check the
/// order of the writes and the rollback.
/// </summary>
public sealed class FakeVariableStore : IVariableStore
{
    private readonly Dictionary<string, string> _variables = new(StringComparer.Ordinal);
    private readonly HashSet<string> _failingGets = new(StringComparer.Ordinal);
    private readonly HashSet<string> _failingSets = new(StringComparer.Ordinal);
    private readonly HashSet<string> _failingUnsets = new(StringComparer.Ordinal);
    private bool _failingLog;

    /// <summary>Every access in order, for example <c>get:name</c>, <c>set:name</c>, <c>unset:name</c>.</summary>
    public List<string> Log { get; } = new();

    /// <summary>The messages written with <see cref="LogWarn"/>.</summary>
    public List<string> Warnings { get; } = new();

    /// <summary>The names that were written, in order.</summary>
    public List<string> Writes() =>
        Log.FindAll(entry => entry.StartsWith("set:", StringComparison.Ordinal))
            .ConvertAll(entry => entry.Substring(4));

    /// <summary>Puts a value without a log entry.</summary>
    public FakeVariableStore With(string name, string value)
    {
        _variables[name] = value;
        return this;
    }

    /// <summary>The value without a log entry, or <c>null</c> if there is none.</summary>
    public string? Peek(string name) => _variables.TryGetValue(name, out string? value) ? value : null;

    public FakeVariableStore FailGet(string name)
    {
        _failingGets.Add(name);
        return this;
    }

    public FakeVariableStore FailSet(string name)
    {
        _failingSets.Add(name);
        return this;
    }

    public FakeVariableStore FailUnset(string name)
    {
        _failingUnsets.Add(name);
        return this;
    }

    /// <summary>Lets a set of the variable work again, for example to save again after a failed save.</summary>
    public FakeVariableStore AllowSet(string name)
    {
        _failingSets.Remove(name);
        return this;
    }

    public FakeVariableStore FailLog()
    {
        _failingLog = true;
        return this;
    }

    public string? Get(string name)
    {
        Log.Add("get:" + name);
        if (_failingGets.Contains(name))
        {
            throw new InvalidOperationException("get failed: " + name);
        }

        return _variables.TryGetValue(name, out string? value) && value.Length > 0 ? value : null;
    }

    public void Set(string name, string value)
    {
        Log.Add("set:" + name);
        if (_failingSets.Contains(name))
        {
            throw new InvalidOperationException("set failed: " + name);
        }

        _variables[name] = value;
    }

    public void Unset(string name)
    {
        Log.Add("unset:" + name);
        if (_failingUnsets.Contains(name))
        {
            throw new InvalidOperationException("unset failed: " + name);
        }

        _variables.Remove(name);
    }

    public void LogWarn(string message)
    {
        if (_failingLog)
        {
            throw new InvalidOperationException("log failed");
        }

        Warnings.Add(message);
    }
}
