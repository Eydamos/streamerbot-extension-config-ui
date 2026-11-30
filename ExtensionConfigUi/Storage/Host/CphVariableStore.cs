using ExtensionConfigUi.Internal;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Storage.Host;

/// <summary>
/// The variable store of Streamer.bot: a thin wrapper around <c>CPH</c>. It always uses the persisted variables and
/// reads only strings, because the host gives no way to tell a stored string from another type.
/// </summary>
internal sealed class CphVariableStore : IVariableStore
{
    private readonly IInlineInvokeProxy _cph;

    public CphVariableStore(IInlineInvokeProxy cph)
    {
        _cph = Guard.NotNull(cph, nameof(cph));
    }

    public string? Get(string name)
    {
        string? text = _cph.GetGlobalVar<string>(name, true);
        return string.IsNullOrEmpty(text) ? null : text;
    }

    public void Set(string name, string value) => _cph.SetGlobalVar(name, value, true);

    public void Unset(string name) => _cph.UnsetGlobalVar(name, true);

    public void LogWarn(string message) => _cph.LogWarn(message);
}
