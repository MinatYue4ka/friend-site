using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Komplimentik;

public partial class MainWindow : Window
{
    private static readonly string[] Compliments =
    {
        "Ты — как тёплый плед и какао в дождливый день ☕",
        "Твоя улыбка способна зарядить больше, чем розетка 🔌✨",
        "Если бы милота была преступлением, тебя бы уже разыскивал Интерпол 🕵️‍♀️",
        "Ты умнее, чем Google, и добрее, чем котёнок 🐾",
        "Рядом с тобой даже понедельники становятся терпимыми 🌈",
        "Ты — человек-праздник. Даже конфетти завидует 🎉",
        "Учёные доказали: 5 минут с тобой = +100 к настроению 🧪",
        "Ты сияешь ярче, чем экран телефона в 3 часа ночи 📱✨",
        "С тобой хочется делить последний кусочек пиццы. А это о многом говорит 🍕",
        "Ты прекрасна, как выходной, который внезапно оказался длиннее 🛌",
        "Даже кактусы расцветают, когда ты проходишь мимо 🌵🌸",
        "Ты — причина, по которой смайлики придумали в первую очередь 😊",
        "Твой смех надо занести в список чудес света. Восьмым пунктом 🌍",
        "Если бы существовала олимпиада по обаянию — золото было бы твоим 🥇",
        "Ты как Wi-Fi: когда ты рядом, всё сразу работает лучше 📶",
        "Звёзды ночью светят только потому, что подсмотрели, как ты улыбаешься ⭐",
        "Ты слаще, чем последняя конфета в коробке 🍬",
        "Твоё настроение должно продаваться в аптеке как лекарство от грусти 💊💖",
        "Даже будильник звонит нежнее, когда знает, что будит тебя ⏰",
        "Ты доказательство того, что идеальные люди существуют 💯",
    };

    private static readonly string[] CatMoods = { "😺", "😸", "😻", "🐱", "😽", "🐈" };
    private static readonly string[] PetReactions =
    {
        "Мурррр... 💕", "*довольно урчит* 😻", "Мяу! Ещё! 🐾",
        "*подставляет пузико* 🥰", "Муррчание на максимум! 🔊💗",
        "*трётся о ладошку* 😽", "Мур-мур-мур... это лучший день! ✨",
    };

    private readonly Random _random = new();
    private int _lovePercent;
    private int _complimentCount;
    private int _lastComplimentIndex = -1;
    private bool _maxLoveCelebrated;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnComplimentClick(object? sender, RoutedEventArgs e)
    {
        int index;
        do
        {
            index = _random.Next(Compliments.Length);
        } while (index == _lastComplimentIndex && Compliments.Length > 1);
        _lastComplimentIndex = index;

        _complimentCount++;
        ShowMessage(Compliments[index]);
        CatFace.Text = CatMoods[_random.Next(CatMoods.Length)];
        PopCat();
        AddLove(10);
        SpawnHearts(7);

        CounterText.Text = _complimentCount switch
        {
            1 => "Первый комплимент! 💝",
            < 5 => $"Комплиментов получено: {_complimentCount} 💖",
            < 10 => $"Уже {_complimentCount}! Котик старается 😤💗",
            _ => $"{_complimentCount} комплиментов! Ты официально самая любимая 👑",
        };
    }

    private void OnPetClick(object? sender, RoutedEventArgs e)
    {
        ShowMessage(PetReactions[_random.Next(PetReactions.Length)]);
        CatFace.Text = "😻";
        PopCat();
        AddLove(5);
        SpawnHearts(4);
    }

    private void ShowMessage(string text)
    {
        ComplimentText.Opacity = 0;
        DispatcherTimer.RunOnce(() =>
        {
            ComplimentText.Text = text;
            ComplimentText.Opacity = 1;
        }, TimeSpan.FromMilliseconds(180));
    }

    private void PopCat()
    {
        CatBadge.Classes.Add("pop");
        DispatcherTimer.RunOnce(() => CatBadge.Classes.Remove("pop"), TimeSpan.FromMilliseconds(200));
    }

    private void AddLove(int amount)
    {
        _lovePercent = Math.Min(100, _lovePercent + amount);
        LoveLabel.Text = $"{_lovePercent}%";

        var trackWidth = LoveTrack.Bounds.Width;
        if (trackWidth > 0)
        {
            LoveFill.Width = trackWidth * _lovePercent / 100.0;
        }

        if (_lovePercent >= 100 && !_maxLoveCelebrated)
        {
            _maxLoveCelebrated = true;
            LoveLabel.Text = "МАКСИМУМ! 👑";
            ShowMessage("Уровень любви достигнут: БЕСКОНЕЧНОСТЬ! Ты — самая-самая! 👑💖✨");
            CatFace.Text = "😻";
            SpawnHearts(20);
        }
    }

    private void SpawnHearts(int count)
    {
        string[] hearts = { "💖", "💗", "💕", "✨", "🌸", "💫", "🌟" };
        for (var i = 0; i < count; i++)
        {
            var heart = new TextBlock
            {
                Text = hearts[_random.Next(hearts.Length)],
                FontSize = 16 + _random.Next(18),
                FontFamily = new Avalonia.Media.FontFamily("Segoe UI Emoji, Noto Color Emoji, Apple Color Emoji"),
                Opacity = 1,
            };

            var startX = 40 + _random.NextDouble() * (Width - 80);
            var startY = Height - 120;
            Canvas.SetLeft(heart, startX);
            Canvas.SetTop(heart, startY);
            HeartsCanvas.Children.Add(heart);

            AnimateHeart(heart, startY, 1.7 + _random.NextDouble());
        }
    }

    private void AnimateHeart(TextBlock heart, double startY, double durationSeconds)
    {
        var driftX = (_random.NextDouble() - 0.5) * 90;
        var startX = Canvas.GetLeft(heart);
        var start = DateTime.Now;

        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        timer.Tick += (_, _) =>
        {
            var progress = (DateTime.Now - start).TotalSeconds / durationSeconds;
            if (progress >= 1)
            {
                timer.Stop();
                HeartsCanvas.Children.Remove(heart);
                return;
            }

            Canvas.SetTop(heart, startY - progress * 460);
            Canvas.SetLeft(heart, startX + Math.Sin(progress * Math.PI * 2.5) * 22 + driftX * progress);
            heart.Opacity = 1 - progress * progress;
        };
        timer.Start();
    }

    private void OnDragWindow(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnMinimizeClick(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
