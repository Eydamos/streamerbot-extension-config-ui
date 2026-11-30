namespace ExtensionConfigUi.Internal;

/// <summary>
/// The names of the global variables of a config. The values variable is named like the config. The suffixes are
/// reserved, the builder rejects them.
/// </summary>
internal static class VariableNames
{
    public const string SchemaSuffix = "_schema";
    public const string BackupSuffix = "_backup";

    /// <summary>The variable with the schema, for example <c>subathon_schema</c>.</summary>
    public static string Schema(string configName) => configName + SchemaSuffix;

    /// <summary>The variable with the saved old content, for example <c>subathon_backup</c>.</summary>
    public static string Backup(string configName) => configName + BackupSuffix;
}
