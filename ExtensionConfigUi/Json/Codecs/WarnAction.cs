using ExtensionConfigUi.Api;

namespace ExtensionConfigUi.Json.Codecs;

/// <summary>Reports a problem with a stored value. The arguments are the values that the message is made of.</summary>
internal delegate void WarnAction(ConfigWarningCode code, string message, params string[] args);
