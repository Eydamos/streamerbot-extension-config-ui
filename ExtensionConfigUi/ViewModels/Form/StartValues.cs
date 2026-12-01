namespace ExtensionConfigUi.ViewModels.Form;

/// <summary>The values that the form starts with. The user chooses in the conflict dialog.</summary>
internal enum StartValues
{
    /// <summary>The stored values, if there are any that can be read. Otherwise the defaults.</summary>
    Stored,

    /// <summary>The defaults of the description.</summary>
    Defaults,
}
