namespace ExtensionConfigUi.Storage.Host;

/// <summary>
/// The persisted global variables of the host and its log. The members throw whatever the host throws, the caller
/// catches it.
/// </summary>
internal interface IVariableStore
{
    /// <summary>The text of a variable, or <c>null</c> if it is missing or empty.</summary>
    string? Get(string name);

    void Set(string name, string value);

    void Unset(string name);

    void LogWarn(string message);
}
