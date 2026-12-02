using System;

namespace ExtensionConfigUi.ViewModels.Structure;

/// <summary>
/// The page that the window shows. The form and all its pages share one selection, so the page that is selected is stored in
/// one place only.
/// </summary>
internal sealed class PageSelection
{
    public PageViewModel? Selected { get; private set; }

    /// <summary>Comes after the selected page changed.</summary>
    public event EventHandler? Changed;

    public void Select(PageViewModel? page)
    {
        if (page == Selected)
        {
            return;
        }

        Selected = page;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
