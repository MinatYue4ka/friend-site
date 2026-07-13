using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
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
    };

    private static readonly string[] CatMoods = { "😺", "😸", "😻", "🐱", "😽", "🐈" };
    private static readonly string[] PetReactions =
    {
        "Мурррр... 💕", "*довольно урчит* 😻", "Мяу! Ещё! 🐾",
        "*подставляет пузико* 🥰", "Муррчание на максимум! 🔊💗",
    };

    private readonly Random _random = new();
    private int _complimentCount;
    private int _lastComplimentIndex = -1;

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

        ComplimentText.Text = Compliments[index];
        CatFace.Text = CatMoods[_random.Next(CatMoods.Length)];

        _complimentCount++;
        CounterText.Text = _complimentCount switch
        {
            1 => "Первый комплимент! 💝",
            < 5 => $"Комплиментов получено: {_complimentCount} 💖",
            < 10 => $"Уже {_complimentCount}! Котик старается 😤💗",
            _ => $"{_complimentCount} комплиментов! Ты официально самая любимая 👑",
        };

        SpawnHearts(6);
    }

    private void OnPetClick(object? sender, RoutedEventArgs e)
    {
        ComplimentText.Text = PetReactions[_random.Next(PetReactions.Length)];
        CatFace.Text = "😻";
        SpawnHearts(3);
    }

    private void SpawnHearts(int count)
    {
        string[] hearts = { "💖", "💗", "💕", "✨", "🌸" };
        for (var i = 0; i < count; i++)
        {
            var heart = new TextBlock
            {
                Text = hearts[_random.Next(hearts.Length)],
                FontSize = 18 + _random.Next(16),
                Opacity = 1,
            };

            var startX = 40 + _random.NextDouble() * (Width - 80);
            var startY = Height - 120;
            Canvas.SetLeft(heart, startX);
            Canvas.SetTop(heart, startY);
            HeartsCanvas.Children.Add(heart);

            AnimateHeart(heart, startY, 1.6 + _random.NextDouble());
        }
    }

    private void AnimateHeart(TextBlock heart, double startY, double durationSeconds)
    {
        var driftX = (_random.NextDouble() - 0.5) * 80;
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

            Canvas.SetTop(heart, startY - progress * 380);
            Canvas.SetLeft(heart, startX + Math.Sin(progress * Math.PI * 2) * 20 + driftX * progress);
            heart.Opacity = 1 - progress;
        };
        timer.Start();
    }
}
