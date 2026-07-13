using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering;

namespace Komplimentik;

/// <summary>
/// Рисует пиксельный спрайт из текстовой карты: каждый символ — один пиксель,
/// точка — прозрачный пиксель.
/// </summary>
public class PixelArtControl : Control, ICustomHitTest
{
    public static readonly Dictionary<char, Color> Colors = new()
    {
        ['K'] = Color.Parse("#4a3123"), // тёмный контур
        ['O'] = Color.Parse("#f2a24e"), // рыжий
        ['S'] = Color.Parse("#d9812f"), // полоски
        ['W'] = Color.Parse("#ffffff"), // белый
        ['P'] = Color.Parse("#e8829e"), // розовый нос
        ['E'] = Color.Parse("#2e2018"), // глаза
        ['B'] = Color.Parse("#aadcf5"), // небо
        ['Y'] = Color.Parse("#f7d051"), // солнце
        ['G'] = Color.Parse("#6fbf58"), // листья
        ['g'] = Color.Parse("#4e9440"), // тёмные листья
        ['T'] = Color.Parse("#c96a4a"), // горшок
        ['R'] = Color.Parse("#e56a8e"), // клубок / сердечки
        ['r'] = Color.Parse("#b84a6c"), // нитки клубка
        ['M'] = Color.Parse("#f7f0e0"), // молоко
        ['b'] = Color.Parse("#7aa3d9"), // миска / рыбка
        ['A'] = Color.Parse("#9a9a9a"), // мышка
        ['V'] = Color.Parse("#b06ae0"), // крылья бабочки
        ['v'] = Color.Parse("#d9a8f0"), // светлые крылья
    };

    private static readonly Dictionary<char, IBrush> Palette = BuildPalette();

    private static Dictionary<char, IBrush> BuildPalette()
    {
        var palette = new Dictionary<char, IBrush>();
        foreach (var (key, color) in Colors)
        {
            palette[key] = new SolidColorBrush(color);
        }
        return palette;
    }

    private string[] _frame = Array.Empty<string>();
    private bool _flipX;

    public double PixelSize { get; set; } = 6;

    public string[] Frame
    {
        get => _frame;
        set
        {
            if (ReferenceEquals(_frame, value))
            {
                return;
            }
            _frame = value;
            InvalidateMeasure();
            InvalidateVisual();
        }
    }

    public bool FlipX
    {
        get => _flipX;
        set
        {
            if (_flipX == value)
            {
                return;
            }
            _flipX = value;
            InvalidateVisual();
        }
    }

    private int FrameWidth
    {
        get
        {
            var width = 0;
            foreach (var row in _frame)
            {
                width = Math.Max(width, row.Length);
            }
            return width;
        }
    }

    protected override Size MeasureOverride(Size availableSize)
        => new(FrameWidth * PixelSize, _frame.Length * PixelSize);

    public override void Render(DrawingContext context)
    {
        var width = FrameWidth;
        for (var y = 0; y < _frame.Length; y++)
        {
            var row = _frame[y];
            for (var x = 0; x < row.Length; x++)
            {
                if (!Palette.TryGetValue(row[x], out var brush))
                {
                    continue;
                }
                var drawX = _flipX ? width - 1 - x : x;
                // +0.5 перекрывает соседний пиксель, чтобы не было тонких швов
                context.FillRectangle(brush, new Rect(drawX * PixelSize, y * PixelSize, PixelSize + 0.5, PixelSize + 0.5));
            }
        }
    }

    public bool HitTest(Point point) => new Rect(Bounds.Size).Contains(point);
}
