using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Komplimentik;

public partial class MainWindow : Window
{
    private enum CatState { Walking, Sitting, Washing, Sleeping, Staring, Tygydyk }

    private const double CatScale = 6;
    private const double CatWidth = 26 * CatScale;
    private const double CatHeight = 18 * CatScale;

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
        "Я главный на этом компьютере.",
        "Слышу, как открывают холодильник!",
        "Хвост мой, но я его не контролирую.",
        "Не мешай, я слежу за курсором.",
        "Твой рабочий стол — мой рабочий стол.",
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

    private static readonly string[] StarePhrases =
    {
        "Смотрю в одну точку. Так надо.",
        "Там определённо что-то есть…",
        "Вижу то, чего не видишь ты.",
        "*многозначительно смотрит в пустоту*",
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
    private double _x;
    private int _y;
    private double _targetX;
    private int _minX;
    private int _maxX;
    private int _direction = 1;
    private long _tick;
    private bool _ready;

    public MainWindow()
    {
        InitializeComponent();

        // Котик стоит у нижнего края своего маленького прозрачного окна
        Canvas.SetLeft(Cat, (Width - CatWidth) / 2);
        Canvas.SetTop(Cat, Height - CatHeight);
        UpdateCatVisual();

        _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(130) };
        _animTimer.Tick += OnAnimTick;
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        var screen = Screens.Primary ?? Screens.All[0];
        var area = screen.WorkingArea;
        var scale = screen.Scaling;
        var windowWidth = (int)(Width * scale);
        var windowHeight = (int)(Height * scale);

        // Котик ходит по нижнему краю рабочей области — над панелью задач
        _minX = area.X;
        _maxX = area.Right - windowWidth;
        _y = area.Bottom - windowHeight;
        _x = area.X + (area.Width - windowWidth) / 2.0;
        Position = new PixelPoint((int)_x, _y);

        _ready = true;
        _animTimer.Start();
        ScheduleNextDecision(1.0);
        ShowPhrase("Мяу! Я теперь живу на твоём экране.");
    }

    private void OnAnimTick(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        _tick++;

        // Если котика перетащили мышкой — продолжаем с нового места
        _x = Position.X;

        if (_state is CatState.Walking or CatState.Tygydyk)
        {
            var speed = _state == CatState.Tygydyk ? 26 : 4;
            _x += speed * _direction;

            if (_state == CatState.Tygydyk)
            {
                if (_x <= _minX || _x >= _maxX)
                {
                    _direction = -_direction;
                    _x = Math.Clamp(_x, _minX, _maxX);
                }
            }
            else if ((_direction > 0 && _x >= _targetX) || (_direction < 0 && _x <= _targetX))
            {
                _x = _targetX;
                EnterState(CatState.Sitting);
            }
        }

        _x = Math.Clamp(_x, _minX, _maxX);
        Position = new PixelPoint((int)_x, _y);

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
        Canvas.SetTop(Cat, Height - CatHeight + breath);
    }

    private void ScheduleNextDecision(double delaySeconds)
    {
        _stateSchedule?.Dispose();
        _stateSchedule = DispatcherTimer.RunOnce(
            () => Dispatcher.UIThread.Post(DecideNextActivity),
            TimeSpan.FromSeconds(delaySeconds));
    }

    private void DecideNextActivity()
    {
        var roll = _random.Next(100);
        if (roll < 32)
        {
            StartWalk(_minX + _random.NextDouble() * (_maxX - _minX));
        }
        else if (roll < 50)
        {
            EnterState(CatState.Sitting);
        }
        else if (roll < 64)
        {
            EnterState(CatState.Washing);
        }
        else if (roll < 78)
        {
            EnterState(CatState.Sleeping);
        }
        else if (roll < 88)
        {
            EnterState(CatState.Staring);
        }
        else
        {
            EnterState(CatState.Tygydyk);
        }
    }

    private void StartWalk(double targetX)
    {
        _targetX = Math.Clamp(targetX, _minX, _maxX);
        _direction = _targetX >= _x ? 1 : -1;
        _state = CatState.Walking;
        _stateSchedule?.Dispose();

        if (Math.Abs(_targetX - _x) < 12)
        {
            EnterState(CatState.Sitting);
        }
    }

    private void EnterState(CatState state)
    {
        _state = state;

        var duration = state switch
        {
            CatState.Sitting => 3 + _random.NextDouble() * 3,
            CatState.Washing => 3 + _random.NextDouble() * 2,
            CatState.Sleeping => 7 + _random.NextDouble() * 5,
            CatState.Staring => 3 + _random.NextDouble() * 3,
            CatState.Tygydyk => 2.8,
            _ => 3,
        };
        ScheduleNextDecision(duration);

        var chance = state == CatState.Tygydyk ? 100 : 55;
        if (_random.Next(100) < chance)
        {
            ShowPhrase(PhraseForState());
        }
    }

    private string PhraseForState() => _state switch
    {
        CatState.Sleeping => SleepPhrases[_random.Next(SleepPhrases.Length)],
        CatState.Washing => WashPhrases[_random.Next(WashPhrases.Length)],
        CatState.Staring => StarePhrases[_random.Next(StarePhrases.Length)],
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
        var left = Math.Clamp((Width - Bubble.Bounds.Width) / 2, 4, Width - Bubble.Bounds.Width - 4);
        var top = Height - CatHeight - Bubble.Bounds.Height - 2;
        Canvas.SetLeft(Bubble, left);
        Canvas.SetTop(Bubble, Math.Max(0, top));
    }

    private void OnCatPressed(object? sender, PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(this);
        if (!point.Properties.IsLeftButtonPressed)
        {
            return; // правая кнопка — контекстное меню
        }

        if (_state == CatState.Sleeping)
        {
            ShowPhrase("Мя?! Я вообще-то спал!");
            DecideNextActivity();
        }
        else
        {
            ShowPhrase(PetPhrases[_random.Next(PetPhrases.Length)]);
        }

        // Котика можно перетащить в другое место экрана
        BeginMoveDrag(e);
        e.Handled = true;
    }

    private void OnPetMenu(object? sender, RoutedEventArgs e)
        => ShowPhrase(PetPhrases[_random.Next(PetPhrases.Length)]);

    private void OnTygydykMenu(object? sender, RoutedEventArgs e)
        => EnterState(CatState.Tygydyk);

    private void OnSleepMenu(object? sender, RoutedEventArgs e)
        => EnterState(CatState.Sleeping);

    private void OnCloseMenu(object? sender, RoutedEventArgs e)
    {
        ShowPhrase("Мяу! Пока-пока!");
        DispatcherTimer.RunOnce(() => Dispatcher.UIThread.Post(Close), TimeSpan.FromSeconds(1.2));
    }
}
