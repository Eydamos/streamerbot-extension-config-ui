using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ExtensionConfigUi.Ui.Support;

namespace ExtensionConfigUi.Sandbox.Screenshots;

/// <summary>Makes the images of a window or of its fields, with the pop-ups that are open.</summary>
internal static class WindowImages
{
    // The space around the fields. The fields have a space of their own below them.
    private const double _padding = 16;

    // The fields are as wide as the form and as high as what they draw. An open pop-up is a window of its own, so it is taken
    // apart and put at its place on the screen relative to the fields.
    public static RenderTargetBitmap Render(Window window, FrameworkElement content, Brush background)
    {
        Rect drawn = VisualTreeHelper.GetDescendantBounds(content);
        var fields = new Rect(0, 0, content.ActualWidth, Math.Ceiling(drawn.Bottom));
        Rect inWindow = content.TransformToAncestor(window).TransformBounds(fields);
        var parts = new List<(ImageSource Image, Rect Area)> { (Crop(Snapshot(window), inWindow), fields) };
        Rect bounds = fields;
        foreach (
            Popup popup in VisualTree
                .Descendants(content)
                .OfType<Popup>()
                .Where(popup => popup.IsOpen && popup.Child is not null)
        )
        {
            // The root of the pop-up has a transparent edge for the shadow. Only the visible part of the pop-up sets the size of the
            // picture, so the space around the fields stays the same.
            var root = (FrameworkElement)RootOf(popup.Child);
            parts.Add(
                (Snapshot(root), new Rect(OffsetTo(content, root), new Size(root.ActualWidth, root.ActualHeight)))
            );
            var child = (FrameworkElement)popup.Child;
            bounds.Union(new Rect(OffsetTo(content, child), new Size(child.ActualWidth, child.ActualHeight)));
        }

        bounds.Inflate(_padding, _padding);
        var drawing = new DrawingVisual();
        using (DrawingContext context = drawing.RenderOpen())
        {
            context.DrawRectangle(background, null, new Rect(0, 0, bounds.Width, bounds.Height));
            foreach ((ImageSource image, Rect area) in parts)
            {
                context.DrawImage(image, new Rect(area.X - bounds.X, area.Y - bounds.Y, area.Width, area.Height));
            }
        }

        return Snapshot(drawing, bounds.Size);
    }

    public static RenderTargetBitmap RenderWindow(Window window, Brush background)
    {
        var size = new Size(window.ActualWidth, window.ActualHeight);
        var drawing = new DrawingVisual();
        using (DrawingContext context = drawing.RenderOpen())
        {
            context.DrawRectangle(background, null, new Rect(size));
            context.DrawImage(Snapshot(window), new Rect(size));
        }

        return Snapshot(drawing, size);
    }

    private static RenderTargetBitmap Snapshot(FrameworkElement element) =>
        Snapshot(element, new Size(element.ActualWidth, element.ActualHeight));

    private static RenderTargetBitmap Snapshot(Visual visual, Size size)
    {
        var bitmap = new RenderTargetBitmap(
            (int)Math.Ceiling(size.Width),
            (int)Math.Ceiling(size.Height),
            96,
            96,
            PixelFormats.Pbgra32
        );
        bitmap.Render(visual);
        return bitmap;
    }

    private static CroppedBitmap Crop(BitmapSource bitmap, Rect area)
    {
        int left = Math.Max(0, (int)Math.Floor(area.X));
        int top = Math.Max(0, (int)Math.Floor(area.Y));
        int width = Math.Min(bitmap.PixelWidth - left, (int)Math.Ceiling(area.Width));
        int height = Math.Min(bitmap.PixelHeight - top, (int)Math.Ceiling(area.Height));
        return new CroppedBitmap(bitmap, new Int32Rect(left, top, width, height));
    }

    private static Visual RootOf(Visual visual)
    {
        Visual root = visual;
        while (VisualTreeHelper.GetParent(root) is Visual parent)
        {
            root = parent;
        }

        return root;
    }

    // Where the pop-up is, relative to the fields. The way goes over the screen, because the pop-up is a window of its own.
    private static Point OffsetTo(Visual content, Visual popupRoot)
    {
        Vector onScreen = popupRoot.PointToScreen(new Point()) - content.PointToScreen(new Point());
        Matrix fromDevice = PresentationSource.FromVisual(content)!.CompositionTarget!.TransformFromDevice;
        Vector offset = fromDevice.Transform(onScreen);
        return new Point(offset.X, offset.Y);
    }
}
