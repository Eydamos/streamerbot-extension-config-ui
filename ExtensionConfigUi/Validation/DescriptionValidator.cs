using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;

namespace ExtensionConfigUi.Validation;

/// <summary>
/// Checks a finished description against every rule that needs the whole tree: keys, texts, pages, groups and fields.
/// Problems are reported for the config first, then page by page in definition order, so the result is stable.
/// The rules for names and values that the builder methods check as soon as they are called are not repeated here.
/// </summary>
internal static class DescriptionValidator
{
    private const int _maxPageDepth = 2;

    /// <summary>Checks the description and returns all problems.</summary>
    public static IReadOnlyList<ConfigProblem> Validate(ConfigDescription description)
    {
        var context = new BuildContext();
        Validate(description, context);
        return context.Problems;
    }

    /// <summary>Checks the description and adds all problems to <paramref name="context"/>.</summary>
    public static void Validate(ConfigDescription description, BuildContext context)
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(context, nameof(context));

        TextRules.CheckOptional(description.Title, null, "title of the config", context);
        CheckRoot(description, context);
        CheckKeys(description, context);

        foreach (Node node in description.Root)
        {
            CheckNode(node, 1, context);
        }
    }

    private static void CheckRoot(ConfigDescription description, BuildContext context)
    {
        if (description.Root.Count == 0)
        {
            context.Add(ProblemCode.ConfigEmpty, null, "The config has no fields, groups or pages.");
            return;
        }

        bool hasPages = description.Root.Any(node => node is PageNode);
        bool hasOthers = description.Root.Any(node => node is not PageNode);
        if (hasPages && hasOthers)
        {
            context.Add(
                ProblemCode.RootMixedContent,
                null,
                "The config has pages next to fields or groups. Put everything on pages, or use no pages at all."
            );
        }
    }

    // Keys of pages, groups, fields and group switches share one namespace, because the stored values are flat.
    private static void CheckKeys(ConfigDescription description, BuildContext context)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var reported = new HashSet<string>(StringComparer.Ordinal);
        foreach (Node node in description.AllNodes())
        {
            if (!seen.Add(node.Key) && reported.Add(node.Key))
            {
                context.Add(
                    ProblemCode.KeyDuplicate,
                    node.Key,
                    "The key '"
                        + node.Key
                        + "' is used more than once. Keys of pages, groups, fields and switches must be unique."
                );
            }
        }
    }

    private static void CheckNode(Node node, int depth, BuildContext context)
    {
        switch (node)
        {
            case PageNode page:
                CheckPage(page, depth, context);
                break;
            case GroupNode group:
                CheckGroup(group, context);
                break;
            case FieldNode field:
                FieldRules.Check(field, context);
                break;
        }
    }

    private static void CheckPage(PageNode page, int depth, BuildContext context)
    {
        TextRules.CheckRequired(page.Title, page.Key, "title", context);
        TextRules.CheckOptional(page.Subtitle, page.Key, "subtitle", context);

        if (depth > _maxPageDepth)
        {
            context.Add(
                ProblemCode.PageDepthExceeded,
                page.Key,
                "Pages can be nested only " + _maxPageDepth + " levels deep."
            );
        }

        // Only a page inside a folder has a subtitle, because it is shown in the overview of that folder.
        if (page.Subtitle is not null && depth < _maxPageDepth)
        {
            context.Add(
                ProblemCode.SubtitleNotAllowed,
                page.Key,
                "Only a page inside another page can have a subtitle."
            );
        }

        if (page.Children.Count == 0)
        {
            context.Add(ProblemCode.PageEmpty, page.Key, "The page has no fields, groups or pages.");
        }
        else if (page.Children.Any(child => child is PageNode) && page.Children.Any(child => child is not PageNode))
        {
            context.Add(
                ProblemCode.PageMixedContent,
                page.Key,
                "The page holds pages and also fields or groups. A page holds either pages or fields and groups."
            );
        }

        foreach (Node child in page.Children)
        {
            CheckNode(child, depth + 1, context);
        }
    }

    private static void CheckGroup(GroupNode group, BuildContext context)
    {
        TextRules.CheckRequired(group.Title, group.Key, "title", context);
        TextRules.CheckOptional(group.Help, group.Key, "help text", context);

        if (group.Children.Count == 0)
        {
            context.Add(ProblemCode.GroupEmpty, group.Key, "The group has no fields.");
        }

        foreach (FieldNode field in group.Children)
        {
            FieldRules.Check(field, context);
        }
    }
}
