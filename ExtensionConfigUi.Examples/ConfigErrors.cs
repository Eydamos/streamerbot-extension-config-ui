using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Exceptions;

public static class ConfigErrors
{
    public static ConfigDefinition HandlingErrors()
    {
        // region wiki:handling-errors
        try
        {
            return ConfigBuilder
                .Create("anna", "subathon")
                .Integer("goal", f => f.Label("Goal").Min(1).Max(100).Default(10))
                .Build();
        }
        catch (ConfigDefinitionException exception)
        {
            foreach (ConfigProblem problem in exception.Problems)
            {
                Console.WriteLine(problem.Key + ": " + problem.Message);
            }

            throw;
        }
        // endregion
    }

    public static string CollectedProblems()
    {
        // region wiki:collected-problems
        try
        {
            ConfigBuilder
                .Create("anna", "subathon")
                .Integer("goal", f => f.Label("Goal").Min(10).Max(1).Default(5))
                .Choice("mode", f => f.Label("Mode"))
                .Build();
        }
        catch (ConfigDefinitionException exception)
        {
            return exception.Message;
        }
        // endregion

        return string.Empty;
    }

    public static string InvalidKey()
    {
        // region wiki:invalid-key
        try
        {
            ConfigBuilder.Create("anna", "subathon").Bool("Enabled", f => f.Label("Enabled"));
        }
        catch (ConfigDefinitionException exception)
        {
            return exception.Message;
        }
        // endregion

        return string.Empty;
    }
}
