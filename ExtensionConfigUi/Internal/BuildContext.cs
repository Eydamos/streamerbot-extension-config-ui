using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Validation;

namespace ExtensionConfigUi.Internal;

/// <summary>Collects the problems that the builders notice while they create the model, for example a value set twice.</summary>
internal sealed class BuildContext
{
    private readonly List<ConfigProblem> _problems = new();

    public IReadOnlyList<ConfigProblem> Problems => new ReadOnlyCollection<ConfigProblem>(_problems.ToList());

    public void Add(ProblemCode code, string? key, string message) =>
        _problems.Add(new ConfigProblem(code, key, message));
}
