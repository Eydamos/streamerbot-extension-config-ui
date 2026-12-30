namespace ExtensionConfigUi.ViewModels.Dialogs;

/// <summary>A row of the conflict dialog: a variable and its owner.</summary>
internal sealed class ConflictRowViewModel
{
    public ConflictRowViewModel(string variableName, string owner)
    {
        VariableName = variableName;
        Owner = owner;
    }

    public string VariableName { get; }

    public string Owner { get; }
}
