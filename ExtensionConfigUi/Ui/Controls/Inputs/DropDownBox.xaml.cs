using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Controls;

namespace ExtensionConfigUi.Ui.Controls.Inputs;

/// <summary>A closed field with a text that opens a pop-up. The pop-up holds <see cref="DropContent"/>.</summary>
internal sealed partial class DropDownBox : UserControl
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(DropDownBox),
        new PropertyMetadata(string.Empty)
    );

    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen),
        typeof(bool),
        typeof(DropDownBox),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsOpenChanged)
    );

    public static readonly DependencyProperty DropContentProperty = DependencyProperty.Register(
        nameof(DropContent),
        typeof(object),
        typeof(DropDownBox),
        new PropertyMetadata(null)
    );

    public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(
        nameof(Symbol),
        typeof(SymbolRegular),
        typeof(DropDownBox),
        new PropertyMetadata(SymbolRegular.ChevronDown24)
    );

    private Window? _window;

    public DropDownBox()
    {
        InitializeComponent();
        PreviewKeyDown += OnEscape;
        Unloaded += (_, _) => StopWatchingTheWindow();
    }

    /// <summary>The text of the closed field.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>The symbol at the right edge of the closed field.</summary>
    public SymbolRegular Symbol
    {
        get => (SymbolRegular)GetValue(SymbolProperty);
        set => SetValue(SymbolProperty, value);
    }

    /// <summary>What the pop-up shows.</summary>
    public object? DropContent
    {
        get => GetValue(DropContentProperty);
        set => SetValue(DropContentProperty, value);
    }

    /// <summary>Closes the pop-up and gives the focus back to the closed field. For the keys and clicks in the pop-up.</summary>
    public void Close()
    {
        IsOpen = false;
        Toggle.Focus();
    }

    // Without this, Esc reaches the window, which closes as a whole while the pop-up stays open.
    private void OnEscape(object sender, KeyEventArgs e)
    {
        if (IsOpen && e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }

    private static void OnIsOpenChanged(DependencyObject box, DependencyPropertyChangedEventArgs e) =>
        ((DropDownBox)box).WatchTheWindow((bool)e.NewValue);

    // While the pop-up is open, a click in the window beside the pop-up closes it, and so does a window that is not active any more.
    private void WatchTheWindow(bool isOpen)
    {
        StopWatchingTheWindow();
        if (isOpen && Window.GetWindow(this) is { } window)
        {
            _window = window;
            window.AddHandler(PreviewMouseDownEvent, new MouseButtonEventHandler(OnMouseDownInTheWindow), true);
            window.Deactivated += OnWindowDeactivated;
        }
    }

    private void StopWatchingTheWindow()
    {
        if (_window is null)
        {
            return;
        }

        _window.RemoveHandler(PreviewMouseDownEvent, new MouseButtonEventHandler(OnMouseDownInTheWindow));
        _window.Deactivated -= OnWindowDeactivated;
        _window = null;
    }

    private void OnMouseDownInTheWindow(object sender, MouseButtonEventArgs e)
    {
        if (!IsInPopup(e.OriginalSource as DependencyObject))
        {
            IsOpen = false;
        }
    }

    private void OnWindowDeactivated(object? sender, EventArgs e) => IsOpen = false;

    private bool IsInPopup(DependencyObject? element)
    {
        while (element is not null)
        {
            if (element == PopupFrame)
            {
                return true;
            }

            element = element is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);
        }

        return false;
    }
}
