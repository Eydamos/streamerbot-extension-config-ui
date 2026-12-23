using System;
using System.IO;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Host;

/// <summary>
/// Finds out if the window is dark or light. Streamer.bot keeps its choice in <c>data\settings.json</c> (<c>useDarkMode</c>).
/// That file is internal and can change with an update of Streamer.bot, so a problem with it is never an error: the window then
/// follows the theme of Windows, and if that is not known either, it is dark.
/// </summary>
internal static class HostSettings
{
    private const string _settingsFile = @"data\settings.json";
    private const string _useDarkMode = "useDarkMode";

    public static bool UseDarkMode(string? hostFolder) =>
        ReadUseDarkMode(hostFolder) ?? ReadWindowsUsesDarkMode() ?? true;

    /// <summary>The choice of Streamer.bot, or <c>null</c> if the file or the entry is missing or not readable.</summary>
    public static bool? ReadUseDarkMode(string? hostFolder)
    {
        if (string.IsNullOrEmpty(hostFolder))
        {
            return null;
        }

        try
        {
            return ParseUseDarkMode(File.ReadAllText(Path.Combine(hostFolder, _settingsFile)));
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>The value of <c>useDarkMode</c> in the text, or <c>null</c> if the text is no JSON object or the entry is no bool.</summary>
    public static bool? ParseUseDarkMode(string json)
    {
        try
        {
            return
                JObject.Parse(json).TryGetValue(_useDarkMode, StringComparison.Ordinal, out JToken? token)
                && token is JValue { Value: bool useDarkMode }
                ? useDarkMode
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    // True if apps in Windows are dark, false if they are light, null if Windows does not say.
    private static bool? ReadWindowsUsesDarkMode()
    {
        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"
            );
            return key?.GetValue("AppsUseLightTheme") is int appsUseLightTheme ? appsUseLightTheme == 0 : null;
        }
        catch (Exception exception)
            when (exception is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
            return null;
        }
    }
}
