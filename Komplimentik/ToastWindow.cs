using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;

namespace Komplimentik;

/// <summary>
/// Пиксельное всплывающее уведомление в углу экрана (свой аналог системного тоста).
/// </summary>
public class ToastWindow : Window
{
    private readonly TextBlock _title;
    private readonly TextBlock _message;
    private IDisposable? _hideTimer;

    public ToastWindow()
    {
        WindowDecorations = Avalonia.Controls.WindowDecorations.None;
        TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
        Background = null;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        CanResize = false;
        SizeToContent = SizeToContent.WidthAndHeight;

        _title = new TextBlock
        {
            FontFamily = new FontFamily("Consolas, DejaVu Sans Mono, Noto Color Emoji, monospace"),
            FontSize = 15,
            FontWeight = FontWeight.Bold,
            Foreground = new SolidColorBrush(Color.Parse("#4a3123")),
        };
        _message = new TextBlock
        {
            FontFamily = new FontFamily("Consolas, DejaVu Sans Mono, Noto Color Emoji, monospace"),
            FontSize = 13,
            Foreground = new SolidColorBrush(Color.Parse("#4a3123")),
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 340,
        };

        Content = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#fffdf2")),
            BorderBrush = new SolidColorBrush(Color.Parse("#4a3123")),
            BorderThickness = new Thickness(3),
            Padding = new Thickness(14, 10),
            Child = new StackPanel
            {
                Spacing = 6,
                Children = { _title, _message },
            },
        };

        PointerPressed += (_, _) => Hide();
    }

    public void ShowToast(string title, string message, PixelRect workArea, double scaling, double seconds = 7)
    {
        _title.Text = title;
        _message.Text = message;

        Show();

        // Позиция считается после первой раскладки, когда известен размер тоста
        Dispatcher.UIThread.Post(() =>
        {
            var width = (int)(Bounds.Width * scaling);
            Position = new PixelPoint(workArea.Right - width - 16, workArea.Y + 16);
        }, DispatcherPriority.Loaded);

        _hideTimer?.Dispose();
        _hideTimer = DispatcherTimer.RunOnce(
            () => Dispatcher.UIThread.Post(Hide),
            TimeSpan.FromSeconds(seconds));
    }
}
