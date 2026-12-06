using System;
using System.Collections.Generic;
using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.Flow.Dialogs;
using ExtensionConfigUi.Flow.Session;
using ExtensionConfigUi.Model.Containers;
using ExtensionConfigUi.Storage;
using ExtensionConfigUi.Tests.Flow.Dialogs;
using ExtensionConfigUi.Tests.Storage;
using ExtensionConfigUi.Text;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.ViewModels.Fields;
using ExtensionConfigUi.ViewModels.Form;
using static ExtensionConfigUi.Tests.ViewModels.ViewModelTestData;

namespace ExtensionConfigUi.Tests.Flow.Session;

/// <summary>Builds sessions on the description of <see cref="StorageTestData"/> for the tests of <see cref="ConfigSession"/>.</summary>
internal static class SessionTestData
{
    /// <summary>A values text of another extension, in our format, so its values can be read.</summary>
    public static string ForeignValues() => StorageTestData.Values("1.0.0", "bob.other");

    /// <summary>Our schema and the values of another extension.</summary>
    public static FakeVariableStore ForeignStore() =>
        StorageTestData.OurStore().With(StorageTestData.ValuesName, ForeignValues());

    /// <summary>An empty store in which writing the values fails.</summary>
    public static FakeVariableStore FailingStore() => new FakeVariableStore().FailSet(StorageTestData.ValuesName);

    public static ConfigSession NewSession(FakeVariableStore store) =>
        ConfigSession.TryOpen(
            StorageTestData.Description,
            new ConfigStorage(store),
            English,
            LibraryVersion.Installed,
            out ConfigSession? session,
            out _
        )
            ? session
            : throw new InvalidOperationException("The config ended before a session.");

    /// <summary>The result of a config that ends before a session, for example because reading fails.</summary>
    public static ConfigUiResult Ended(
        FakeVariableStore store,
        ConfigDescription? description = null,
        SemanticVersion? installed = null
    ) => EndedWithMessage(store, description, installed).Result;

    /// <summary>The result and the message of a config that ends before a session.</summary>
    public static EndedWithMessage EndedWithMessage(
        FakeVariableStore store,
        ConfigDescription? description = null,
        SemanticVersion? installed = null,
        UiLocalizer? localizer = null
    ) =>
        ConfigSession.TryOpen(
            description ?? StorageTestData.Description,
            new ConfigStorage(store),
            localizer ?? English,
            installed ?? LibraryVersion.Installed,
            out _,
            out EndedWithMessage? ended
        )
            ? throw new InvalidOperationException("The config did not end.")
            : ended;

    /// <summary>A session after <see cref="ConfigSession.TryOpen"/> and <see cref="ConfigSession.Start"/>, with its form.</summary>
    public static (ConfigSession Session, ConfigFormViewModel Form) Opened(FakeVariableStore store, FakeDialogs dialogs)
    {
        ConfigSession session = NewSession(store);
        return (session, session.Start(dialogs)!);
    }

    /// <summary>Counts how often <see cref="ConfigSession.Finished"/> comes.</summary>
    public static List<ConfigUiResult?> RecordFinished(ConfigSession session)
    {
        var outcomes = new List<ConfigUiResult?>();
        session.Finished += (_, _) => outcomes.Add(session.Outcome);
        return outcomes;
    }

    /// <summary>Changes the text field "greeting", so the form has a change since it was opened.</summary>
    public static void ChangeGreeting(ConfigFormViewModel form, string value) =>
        Field<TextFieldViewModel>(form, "greeting").Value = value;
}
