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
    private static readonly Dictionary<char, IBrush> Palette = new()
    {
        ['K'] = new SolidColorBrush(Color.Parse("#4a3123")), // тёмный контур
        ['O'] = new SolidColorBrush(Color.Parse("#f2a24e")), // рыжий
        ['S'] = new SolidColorBrush(Color.Parse("#d9812f")), // полоски
        ['W'] = new SolidColorBrush(Color.Parse("#ffffff")), // белый
        ['P'] = new SolidColorBrush(Color.Parse("#e8829e")), // розовый нос
        ['E'] = new SolidColorBrush(Color.Parse("#2e2018")), // глаза
        ['B'] = new SolidColorBrush(Color.Parse("#aadcf5")), // небо
        ['Y'] = new SolidColorBrush(Color.Parse("#f7d051")), // солнце
        ['G'] = new SolidColorBrush(Color.Parse("#6fbf58")), // листья
        ['g'] = new SolidColorBrush(Color.Parse("#4e9440")), // тёмные листья
        ['T'] = new SolidColorBrush(Color.Parse("#c96a4a")), // горшок
        ['R'] = new SolidColorBrush(Color.Parse("#e56a8e")), // клубок
        ['r'] = new SolidColorBrush(Color.Parse("#b84a6c")), // нитки клубка
        ['M'] = new SolidColorBrush(Color.Parse("#f7f0e0")), // молоко
        ['b'] = new SolidColorBrush(Color.Parse("#7aa3d9")), // миска
    };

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
