using System;
using System.Collections.Generic;
using System.Linq;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Json.Values;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Model.Fields;
using ExtensionConfigUi.Storage.Ownership;
using ExtensionConfigUi.Storage.Reading;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Fields.Choices;
using ExtensionConfigUi.ViewModels.Notices;
using ExtensionConfigUi.ViewModels.Structure;

namespace ExtensionConfigUi.ViewModels.Form;

/// <summary>
/// Builds the form from the description and what was read from the variables: the fields with their start values, the
/// groups and pages, the marks and the messages. It does not write anything.
/// </summary>
internal static class FormLoader
{
    public static ConfigFormViewModel Load(
        ConfigDescription description,
        ReadResult read,
        StartValues start,
        UiText text,
        Action onSave,
        Action onCancel
    )
    {
        Guard.NotNull(description, nameof(description));
        Guard.NotNull(read, nameof(read));
        Guard.NotNull(text, nameof(text));
        OwnershipReport owners =
            read.Status == ReadStatus.Ready && read.Owners is not null
                ? read.Owners
                : throw new ArgumentException("The form needs a result that was read successfully.", nameof(read));

        // What the user compares with: the stored values of this extension, if they can be read. Without them (first start,
        // foreign or unreadable values) every field differs and nothing is marked as new or changed.
        ValuesReadResult? stored = owners.StoredValues is { Status: ValuesReadStatus.Ok } ok ? ok : null;
        ConfigValues? baseline = owners.Values.State == OwnerState.Ours ? stored?.Values : null;
        ConfigValues initial =
            start == StartValues.Stored && stored is not null ? stored.Values : ConfigValues.Defaults(description);
        Dictionary<string, FieldViewModel> fields = CreateFields(description, read, initial, baseline, text);

        var selection = new PageSelection();
        List<GroupViewModel> groups = new();
        var roots = description.Root.Select(node => Build(node, fields, text, groups, selection)).ToList();
        foreach (GroupViewModel group in groups)
        {
            group.UpdateActivity();
        }

        var form = new ConfigFormViewModel(
            description,
            text,
            roots,
            description.Fields().Select(node => fields[node.Key]).ToList(),
            onSave,
            onCancel,
            selection
        );
        foreach (FormNotice notice in NoticesOf(description, read, owners, baseline is not null, text))
        {
            form.Notices.Add(notice);
        }

        form.SelectStartPage(
            read.Warnings.Where(warning => warning.Key is not null).Select(warning => warning.Key!).ToList()
        );
        return form;
    }

    // The fields with their start values. A stored value that was replaced while reading, and a field that the stored values
    // lack, are marked: the user sees that the field is not what was stored.
    private static Dictionary<string, FieldViewModel> CreateFields(
        ConfigDescription description,
        ReadResult read,
        ConfigValues initial,
        ConfigValues? baseline,
        UiText text
    )
    {
        var replacedKeys = read
            .Warnings.Where(warning =>
                warning.Key is not null
                && warning.Code is ConfigWarningCode.InvalidValue or ConfigWarningCode.OptionRemoved
            )
            .Select(warning => warning.Key!)
            .ToHashSet(StringComparer.Ordinal);
        HashSet<string> newKeys = baseline is null
            ? new HashSet<string>()
            : read.MissingKeys.ToHashSet(StringComparer.Ordinal);

        var fields = new Dictionary<string, FieldViewModel>(StringComparer.Ordinal);
        foreach (FieldNode node in description.Fields())
        {
            FieldViewModel field = FieldViewModelFactory.Create(node, text);
            field.Load(initial[node.Key]);
            field.SetBaseline(
                baseline is null
                    ? null
                    : new StoredBaseline(
                        baseline[node.Key],
                        replacedKeys.Contains(node.Key),
                        newKeys.Contains(node.Key)
                    )
            );
            fields.Add(node.Key, field);
        }

        return fields;
    }

    private static NodeViewModel Build(
        Node node,
        Dictionary<string, FieldViewModel> fields,
        UiText text,
        List<GroupViewModel> groups,
        PageSelection selection
    )
    {
        switch (node)
        {
            case FieldNode field:
                return fields[field.Key];
            case GroupNode group:
                BoolFieldViewModel? groupSwitch = group.Switch is null
                    ? null
                    : (BoolFieldViewModel)fields[group.Switch.Key];
                var groupModel = new GroupViewModel(
                    group,
                    text,
                    groupSwitch,
                    group.Children.Select(child => fields[child.Key]).ToList()
                );
                groups.Add(groupModel);
                return groupModel;
            case PageNode page:
                return new PageViewModel(
                    page,
                    text,
                    page.Children.Select(child => Build(child, fields, text, groups, selection)).ToList(),
                    selection
                );
            default:
                throw new ArgumentException("Unknown type of node: " + node.GetType().Name, nameof(node));
        }
    }

    private static IEnumerable<FormNotice> NoticesOf(
        ConfigDescription description,
        ReadResult read,
        OwnershipReport owners,
        bool hasBaseline,
        UiText text
    )
    {
        foreach (ConfigWarning warning in read.Warnings)
        {
            yield return NoticeBuilder.FromWarning(warning, description, text);
        }

        if (
            hasBaseline && NoticeBuilder.ForVersion(owners.Values.Meta?.Version, description, text) is { } versionNotice
        )
        {
            yield return versionNotice;
        }
    }
}
