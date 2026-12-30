using System;
using System.Collections.Generic;
using System.Reflection;

namespace ExtensionConfigUi.Tests.Consumer;

/// <summary>
/// Finds types in a public API that an author's inline action could not compile against without extra references.
/// Only types from mscorlib and from the checked assembly itself are allowed (see the implementation plan for 01-a),
/// with one exception: the <c>CPH</c> type of the host, which every inline action has in scope anyway.
/// </summary>
internal static class ReferenceFreeApi
{
    private const string _hostType = "Streamer.bot.Plugin.Interface.IInlineInvokeProxy";

    private const BindingFlags _allDeclared =
        BindingFlags.Public
        | BindingFlags.NonPublic
        | BindingFlags.Instance
        | BindingFlags.Static
        | BindingFlags.DeclaredOnly;

    public static List<string> Find(Assembly library)
    {
        var violations = new List<string>();
        foreach (Type type in LibraryTypes.Exported(library))
        {
            CheckType(type, library, violations);
        }

        return violations;
    }

    public static List<string> Find(Type type)
    {
        var violations = new List<string>();
        CheckType(type, type.Assembly, violations);
        return violations;
    }

    private static void CheckType(Type type, Assembly library, List<string> violations)
    {
        string owner = type.FullName ?? type.Name;
        Check(type.BaseType, owner + " (base type)", library, violations);
        foreach (Type interfaceType in type.GetInterfaces())
        {
            Check(interfaceType, owner + " (interface)", library, violations);
        }

        CheckAttributes(type.GetCustomAttributesData(), owner, library, violations);

        foreach (MemberInfo member in type.GetMembers(_allDeclared))
        {
            switch (member)
            {
                case MethodBase method when IsVisible(method):
                    CheckMethod(method, owner, library, violations);
                    break;
                case FieldInfo field when field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly:
                    Check(field.FieldType, owner + "." + field.Name + " (field)", library, violations);
                    CheckAttributes(field.GetCustomAttributesData(), owner + "." + field.Name, library, violations);
                    break;
                case PropertyInfo property when IsVisible(property.GetMethod) || IsVisible(property.SetMethod):
                    Check(property.PropertyType, owner + "." + property.Name + " (property)", library, violations);
                    break;
                case EventInfo eventInfo when IsVisible(eventInfo.AddMethod):
                    Check(eventInfo.EventHandlerType, owner + "." + eventInfo.Name + " (event)", library, violations);
                    break;
            }
        }
    }

    private static void CheckMethod(MethodBase method, string owner, Assembly library, List<string> violations)
    {
        string where = owner + "." + method.Name;
        if (method is MethodInfo info)
        {
            Check(info.ReturnType, where + " (return type)", library, violations);
        }

        foreach (ParameterInfo parameter in method.GetParameters())
        {
            Check(parameter.ParameterType, where + " (parameter " + parameter.Name + ")", library, violations);
        }

        CheckAttributes(method.GetCustomAttributesData(), where, library, violations);
    }

    private static void CheckAttributes(
        IEnumerable<CustomAttributeData> attributes,
        string where,
        Assembly library,
        List<string> violations
    )
    {
        foreach (CustomAttributeData attribute in attributes)
        {
            Check(attribute.AttributeType, where + " (attribute)", library, violations);
        }
    }

    private static bool IsVisible(MethodBase? method) =>
        method is not null && (method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly);

    private static void Check(
        Type? type,
        string where,
        Assembly library,
        List<string> violations,
        HashSet<Type>? visitedParameters = null
    )
    {
        if (type is null)
        {
            return;
        }

        visitedParameters ??= new HashSet<Type>();

        if (type.HasElementType)
        {
            Check(type.GetElementType(), where, library, violations, visitedParameters);
            return;
        }

        if (type.IsGenericParameter)
        {
            // A constraint such as where TSelf : Builder<TSelf> leads back to the parameter, so each one is checked once.
            if (!visitedParameters.Add(type))
            {
                return;
            }

            foreach (Type constraint in type.GetGenericParameterConstraints())
            {
                Check(constraint, where + " (constraint)", library, violations, visitedParameters);
            }

            return;
        }

        if (type.IsGenericType)
        {
            foreach (Type argument in type.GetGenericArguments())
            {
                Check(argument, where, library, violations, visitedParameters);
            }

            type = type.GetGenericTypeDefinition();
        }

        Assembly assembly = type.Assembly;
        if (assembly != typeof(object).Assembly && assembly != library && type.FullName != _hostType)
        {
            violations.Add(where + ": " + type.FullName + " is defined in " + assembly.GetName().Name);
        }
    }
}
