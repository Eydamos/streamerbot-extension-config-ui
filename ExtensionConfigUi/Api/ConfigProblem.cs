using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Api;

/// <summary>One problem found in a config description: the key of the affected node and an English message.</summary>
public sealed class ConfigProblem
{
    internal ConfigProblem(ProblemCode code, string? key, string message)
    {
        Code = code;
        Key = key;
        Message = Guard.NotNull(message, nameof(message));
    }

    /// <summary>The key of the affected field, page or group, or <c>null</c> for problems of the config itself.</summary>
    public string? Key { get; }

    /// <summary>What is wrong, in English.</summary>
    public string Message { get; }

    internal ProblemCode Code { get; }

    public override string ToString() => Key is null ? Message : "[" + Key + "] " + Message;
}
