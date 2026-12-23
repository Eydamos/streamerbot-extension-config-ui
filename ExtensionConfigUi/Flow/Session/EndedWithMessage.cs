using ExtensionConfigUi.Api.Results;
using ExtensionConfigUi.ViewModels.Library;

namespace ExtensionConfigUi.Flow.Session;

/// <summary>A config that ended without a form: the result for the extension and the message for the user.</summary>
internal sealed record EndedWithMessage(ConfigUiResult Result, MessageViewModel Message);
