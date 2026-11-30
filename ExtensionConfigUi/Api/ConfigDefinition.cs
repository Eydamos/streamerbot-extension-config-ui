using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;

namespace ExtensionConfigUi.Api;

/// <summary>
/// The finished description of a config, created by <see cref="ConfigBuilder.Build"/>. It is immutable and only
/// handed on to the library, for example to open the config window or to read the stored values.
/// </summary>
public sealed class ConfigDefinition
{
    internal ConfigDefinition(ConfigDescription description)
    {
        Description = Guard.NotNull(description, nameof(description));
    }

    internal ConfigDescription Description { get; }

    public override string ToString() => Description.OwnerId;
}
