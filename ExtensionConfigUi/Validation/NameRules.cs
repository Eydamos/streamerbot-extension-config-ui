using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text;

namespace ExtensionConfigUi.Validation;

/// <summary>
/// The naming rules for the author name, the config name and all keys. A name that breaks them is rejected as soon as
/// the builder method is called, with a <see cref="ConfigDefinitionException"/> that holds exactly one problem.
/// </summary>
internal static class NameRules
{
    private static readonly string[] _reservedSuffixes = { VariableNames.SchemaSuffix, VariableNames.BackupSuffix };

    public static void EnsureValidAuthor(string author) =>
        EnsureValid(Guard.NotNull(author, nameof(author)), ProblemCode.AuthorInvalid, "author name", null);

    public static void EnsureValidConfigName(string name)
    {
        EnsureValid(Guard.NotNull(name, nameof(name)), ProblemCode.NameInvalid, "config name", null);
        foreach (string suffix in _reservedSuffixes)
        {
            if (name.EndsWith(suffix, StringComparison.Ordinal))
            {
                Throw(
                    ProblemCode.NameReservedSuffix,
                    null,
                    "The config name '"
                        + name
                        + "' must not end with '"
                        + VariableNames.SchemaSuffix
                        + "' or '"
                        + VariableNames.BackupSuffix
                        + "', the library uses these names for stored data."
                );
            }
        }
    }

    public static void EnsureValidKey(string key) =>
        EnsureValid(Guard.NotNull(key, nameof(key)), ProblemCode.KeyInvalid, "key", key);

    private static void EnsureValid(string value, ProblemCode invalidCode, string what, string? problemKey)
    {
        ProblemCode? problem = KeyPattern.FindProblem(value, invalidCode);
        if (problem is null)
        {
            return;
        }

        string message =
            problem == ProblemCode.IdentifierTooLong
                ? "The " + what + " '" + value + "' is longer than " + KeyPattern.MaxLength + " characters."
                : "The "
                    + what
                    + " '"
                    + value
                    + "' is invalid. It must start with a lowercase letter and contain only lowercase letters, digits and underscores.";
        Throw(problem.Value, problemKey, message);
    }

    private static void Throw(ProblemCode code, string? key, string message) =>
        throw new ConfigDefinitionException(new[] { new ConfigProblem(code, key, message) });
}
