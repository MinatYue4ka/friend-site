using Avalonia.Controls;

namespace Komplimentik;

/// <summary>
/// Маленькое прозрачное окно для зверьков (мышка, бабочка), за которыми охотится котик.
/// </summary>
public class CritterWindow : Window
{
    public PixelArtControl Art { get; }

    public CritterWindow()
    {
        WindowDecorations = Avalonia.Controls.WindowDecorations.None;
        TransparencyLevelHint = new[] { WindowTransparencyLevel.Transparent };
        Background = null;
        Topmost = true;
        ShowInTaskbar = false;
        ShowActivated = false;
        CanResize = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        IsHitTestVisible = false;

        Art = new PixelArtControl { PixelSize = 5 };
        Content = Art;
    }
}
