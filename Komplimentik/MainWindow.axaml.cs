using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;

namespace Komplimentik;

public partial class MainWindow : Window
{
    private enum CatState { Walking, Sitting, Washing, Sleeping, Tygydyk, Playing, Eating }

    private const double FloorTop = 444;
    private const double CatScale = 6;
    private const double CatWidth = 26 * CatScale;
    private const double CatHeight = 18 * CatScale;
    private const double MinX = 6;
    private const double MaxX = 780 - CatWidth - 6;

    private static readonly string[] GenericPhrases =
    {
        "Мяу!",
        "Мур-мур-мур…",
        "Я не толстый, я пушистый!",
        "Где моя еда, человек?",
        "Я видел птичку. Птичка будет моей.",
        "Эта коробка теперь моя.",
        "Если я помещаюсь — значит, это моё.",
        "Погладь меня… Стоп. Хватит. Ушёл.",
        "Сегодня я спал 16 часов. Это мало.",
        "Где-то здесь летала муха…",
        "Мяу. По-вашему это «привет».",
        "Хочу вкусняшку. Нет, две!",
        "Я главный в этом доме. Это факт.",
        "Слышу, как открывают холодильник!",
        "Хвост мой, но я его не контролирую.",
    };

    private static readonly string[] SleepPhrases =
    {
        "Хррр… мяу… хррр…",
        "Z-z-z…",
        "*сопит в две дырочки*",
        "Мне снятся сосиски…",
    };

    private static readonly string[] WashPhrases =
    {
        "*вылизывает лапку*",
        "Чистота — залог мурчания!",
        "*умывается со всей серьёзностью*",
    };

    private static readonly string[] PlayPhrases =
    {
        "*катает клубочек*",
        "Клубок, сдавайся!",
        "Охота на клубок объявлена!",
    };

    private static readonly string[] EatPhrases =
    {
        "Ням-ням-ням!",
        "*хрустит кормом*",
        "А добавка будет?",
    };

    private static readonly string[] TygydykPhrases =
    {
        "ТЫГЫДЫК-ТЫГЫДЫК-ТЫГЫДЫК!!!",
        "Ночной марафон! Всем разойтись!",
        "Скорость — моё второе имя!",
    };

    private static readonly string[] PetPhrases =
    {
        "Мурррр! Ещё почеши!",
        "*тарахтит как трактор*",
        "Мя! Мне нравится!",
        "Так и быть, можешь гладить.",
    };

    private readonly Random _random = new();
    private readonly DispatcherTimer _animTimer;
    private IDisposable? _stateSchedule;
    private IDisposable? _bubbleHide;

    private CatState _state = CatState.Sitting;
    private CatState _afterWalk = CatState.Sitting;
    private int _faceAfterWalk;
    private double _catX = 320;
    private double _targetX;
    private int _direction = 1;
    private long _tick;

    public MainWindow()
    {
        InitializeComponent();

        WindowDecor.Frame = Sprites.WindowDecor;
        PlantDecor.Frame = Sprites.Plant;
        YarnDecor.Frame = Sprites.Yarn;
        BowlDecor.Frame = Sprites.Bowl;

        UpdateCatVisual();

        _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(130) };
        _animTimer.Tick += OnAnimTick;
        _animTimer.Start();

        ScheduleNextDecision(1.5);
    }

    private void OnAnimTick(object? sender, EventArgs e)
    {
        _tick++;

        if (_state is CatState.Walking or CatState.Tygydyk)
        {
            var speed = _state == CatState.Tygydyk ? 13 : 3.5;
            _catX += speed * _direction;

            if (_state == CatState.Tygydyk)
            {
                if (_catX <= MinX || _catX >= MaxX)
                {
                    _direction = -_direction;
                    _catX = Math.Clamp(_catX, MinX, MaxX);
                }
            }
            else if ((_direction > 0 && _catX >= _targetX) || (_direction < 0 && _catX <= _targetX))
            {
                _catX = _targetX;
                if (_faceAfterWalk != 0)
                {
                    _direction = _faceAfterWalk;
                }
                EnterState(_afterWalk);
            }
        }

        // Клубок дёргается, когда котик с ним играет
        YarnDecor.RenderTransform = _state == CatState.Playing
            ? new TranslateTransform(Math.Sin(_tick * 0.9) * 4, 0)
            : null;

        // Иногда котик сам что-нибудь говорит
        if (!Bubble.IsVisible && _random.Next(75) == 0)
        {
            ShowPhrase(PhraseForState());
        }

        UpdateCatVisual();
        PositionBubble();
    }

    private void UpdateCatVisual()
    {
        Cat.Frame = _state switch
        {
            CatState.Walking => (_tick / 2) % 2 == 0 ? Sprites.CatWalk1 : Sprites.CatWalk2,
            CatState.Tygydyk => _tick % 2 == 0 ? Sprites.CatWalk1 : Sprites.CatWalk2,
            CatState.Washing => (_tick / 3) % 2 == 0 ? Sprites.CatWash1 : Sprites.CatWash2,
            CatState.Sleeping => Sprites.CatSleep,
            _ => Sprites.CatSit,
        };
        Cat.FlipX = _direction < 0;

        // Во сне котик слегка «дышит»
        var breath = _state == CatState.Sleeping && (_tick / 4) % 2 == 0 ? 2 : 0;
        Canvas.SetLeft(Cat, _catX);
        Canvas.SetTop(Cat, FloorTop - CatHeight + 8 + breath);
    }

    private void ScheduleNextDecision(double delaySeconds)
    {
        _stateSchedule?.Dispose();
        _stateSchedule = DispatcherTimer.RunOnce(DecideNextActivity, TimeSpan.FromSeconds(delaySeconds));
    }

    private void DecideNextActivity()
    {
        var roll = _random.Next(100);
        if (roll < 26)
        {
            StartWalk(MinX + _random.NextDouble() * (MaxX - MinX), CatState.Sitting, 0);
        }
        else if (roll < 42)
        {
            EnterState(CatState.Sitting);
        }
        else if (roll < 56)
        {
            EnterState(CatState.Washing);
        }
        else if (roll < 68)
        {
            EnterState(CatState.Sleeping);
        }
        else if (roll < 80)
        {
            EnterState(CatState.Tygydyk);
        }
        else if (roll < 90)
        {
            // Клубок слева: подходим справа и поворачиваемся к нему
            StartWalk(196, CatState.Playing, -1);
        }
        else
        {
            // Миска справа: подходим слева, мордочкой к миске
            StartWalk(600 - CatWidth + 14, CatState.Eating, 1);
        }
    }

    private void StartWalk(double targetX, CatState afterWalk, int faceAfterWalk)
    {
        _targetX = Math.Clamp(targetX, MinX, MaxX);
        _afterWalk = afterWalk;
        _faceAfterWalk = faceAfterWalk;
        _direction = _targetX >= _catX ? 1 : -1;
        _state = CatState.Walking;
        _stateSchedule?.Dispose();

        if (Math.Abs(_targetX - _catX) < 8)
        {
            if (_faceAfterWalk != 0)
            {
                _direction = _faceAfterWalk;
            }
            EnterState(_afterWalk);
        }
    }

    private void EnterState(CatState state)
    {
        _state = state;

        var duration = state switch
        {
            CatState.Sitting => 3 + _random.NextDouble() * 3,
            CatState.Washing => 3 + _random.NextDouble() * 2,
            CatState.Sleeping => 6 + _random.NextDouble() * 4,
            CatState.Tygydyk => 2.8,
            CatState.Playing => 4 + _random.NextDouble() * 2,
            CatState.Eating => 3 + _random.NextDouble() * 2,
            _ => 3,
        };
        ScheduleNextDecision(duration);

        var chance = state == CatState.Tygydyk ? 100 : 60;
        if (_random.Next(100) < chance)
        {
            ShowPhrase(PhraseForState());
        }
    }

    private string PhraseForState() => _state switch
    {
        CatState.Sleeping => SleepPhrases[_random.Next(SleepPhrases.Length)],
        CatState.Washing => WashPhrases[_random.Next(WashPhrases.Length)],
        CatState.Playing => PlayPhrases[_random.Next(PlayPhrases.Length)],
        CatState.Eating => EatPhrases[_random.Next(EatPhrases.Length)],
        CatState.Tygydyk => TygydykPhrases[_random.Next(TygydykPhrases.Length)],
        _ => GenericPhrases[_random.Next(GenericPhrases.Length)],
    };

    private void ShowPhrase(string text)
    {
        BubbleText.Text = text;
        Bubble.IsVisible = true;
        PositionBubble();

        _bubbleHide?.Dispose();
        _bubbleHide = DispatcherTimer.RunOnce(
            () => Dispatcher.UIThread.Post(() => Bubble.IsVisible = false),
            TimeSpan.FromSeconds(3.2));
    }

    private void PositionBubble()
    {
        if (!Bubble.IsVisible)
        {
            return;
        }
        var bubbleWidth = Bubble.Bounds.Width;
        var bubbleHeight = Bubble.Bounds.Height;
        var left = Math.Clamp(_catX + CatWidth / 2 - bubbleWidth / 2, 8, 780 - bubbleWidth - 8);
        var top = FloorTop - CatHeight - bubbleHeight + 2;
        Canvas.SetLeft(Bubble, left);
        Canvas.SetTop(Bubble, Math.Max(44, top));
    }

    private void OnCatPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_state == CatState.Sleeping)
        {
            ShowPhrase("Мя?! Я вообще-то спал!");
            DecideNextActivity();
        }
        else
        {
            ShowPhrase(PetPhrases[_random.Next(PetPhrases.Length)]);
        }
        e.Handled = true;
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
