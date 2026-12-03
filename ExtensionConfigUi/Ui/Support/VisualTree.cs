using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ExtensionConfigUi.Ui.Support;

/// <summary>Walks the visual tree. The window code, the sandbox and the window tests use it to find elements.</summary>
internal static class VisualTree
{
    /// <summary>All elements below the root, in the order of the tree. The root itself is not in the list.</summary>
    public static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        for (int index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, index);
            yield return child;
            foreach (DependencyObject descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }
}
