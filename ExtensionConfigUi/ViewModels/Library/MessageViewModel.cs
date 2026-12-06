using System.Collections.Generic;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Text.Ui;
using ExtensionConfigUi.Text.Ui.Keys;

namespace ExtensionConfigUi.ViewModels.Library;

/// <summary>
/// The texts of a window that the library shows instead of the form: the installed library is too old for the config, or the
/// config could not be opened. Both windows look the same, so one view model holds what differs: the lines, the details and
/// the link.
/// </summary>
internal sealed class MessageViewModel
{
    /// <summary>The page of the releases, where the user finds a newer version of the library.</summary>
    public const string DownloadAddress = "https://github.com/Eydamos/streamerbot-extension-config-ui/releases";

    private MessageViewModel(
        string title,
        string message,
        IReadOnlyList<string> lines,
        string? details,
        bool isCritical,
        string? linkText,
        string closeText
    )
    {
        Title = title;
        Message = message;
        Lines = lines;
        Details = details;
        IsCritical = isCritical;
        LinkText = linkText;
        LinkAddress = linkText is null ? null : DownloadAddress;
        CloseText = closeText;
    }

    public string Title { get; }

    public string Message { get; }

    /// <summary>Short facts below the message, each in its own line.</summary>
    public IReadOnlyList<string> Lines { get; }

    /// <summary>The reason of an error in a quieter color, or <c>null</c>.</summary>
    public string? Details { get; }

    /// <summary>True for an error, false for a warning. The window shows another symbol and color.</summary>
    public bool IsCritical { get; }

    /// <summary>The text of the link to the releases, or <c>null</c> if the window has no link.</summary>
    public string? LinkText { get; }

    public string? LinkAddress { get; }

    public string CloseText { get; }

    /// <summary>The installed library is too old for the config. The window links to the newer version.</summary>
    public static MessageViewModel LibraryTooOld(UiLocalizer localizer, string installedVersion, string requiredVersion)
    {
        Guard.NotNull(localizer, nameof(localizer));
        return new MessageViewModel(
            localizer.Get(WindowKeys.LibraryTooOldTitle),
            localizer.Get(WindowKeys.LibraryTooOldMessage),
            new[]
            {
                localizer.Get(
                    WindowKeys.LibraryTooOldInstalled,
                    Guard.NotNull(installedVersion, nameof(installedVersion))
                ),
                localizer.Get(
                    WindowKeys.LibraryTooOldRequired,
                    Guard.NotNull(requiredVersion, nameof(requiredVersion))
                ),
            },
            null,
            false,
            localizer.Get(WindowKeys.LibraryTooOldDownload),
            localizer.Get(ButtonKeys.Close)
        );
    }

    /// <summary>The config could not be opened. <paramref name="details"/> is the reason.</summary>
    public static MessageViewModel Failed(UiLocalizer localizer, string details)
    {
        Guard.NotNull(localizer, nameof(localizer));
        return new MessageViewModel(
            localizer.Get(WindowKeys.ErrorTitle),
            localizer.Get(WindowKeys.ErrorMessage),
            new List<string>(),
            localizer.Get(WindowKeys.ErrorDetails, Guard.NotNull(details, nameof(details))),
            true,
            null,
            localizer.Get(ButtonKeys.Close)
        );
    }
}
