using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace Komplimentik;

public partial class MainWindow : Window
{
    private enum CatState
    {
        Walking, Sitting, Washing, Sleeping, Staring, Tygydyk,
        Eating, Playing, Hiding, ChasingMouse, WatchingButterfly, LyingCenter,
    }

    private enum CritterKind { None, Mouse, GiftMouse, Butterfly }

    private enum HideSide { Left, Right, Bottom }

    private const double CatScale = 6;
    private const double CatWidth = 26 * CatScale;
    private const double CatHeight = 18 * CatScale;

    #region Фразы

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
        "Скинь мне что-нибудь со стола. Ой, это же я должен.",
        "Я досмотрел за тебя все вкладки. Закрывай.",
        "Пора работать? Не слышал.",
        "Между нами говоря, клавиатура — лучшая лежанка.",
        "Я почистил тебе корзину. Носом.",
    };

    private static readonly string[] SleepPhrases =
    {
        "Хррр… мяу… хррр…",
        "Z-z-z…",
        "*сопит в две дырочки*",
        "Мне снятся сосиски…",
        "*дёргает лапкой во сне*",
    };

    private static readonly string[] WashPhrases =
    {
        "*вылизывает лапку*",
        "Чистота — залог мурчания!",
        "*умывается со всей серьёзностью*",
        "Красивым быть — тяжёлая работа.",
    };

    private static readonly string[] StarePhrases =
    {
        "Смотрю в одну точку. Так надо.",
        "Там определённо что-то есть…",
        "Вижу то, чего не видишь ты.",
        "*многозначительно смотрит в пустоту*",
        "Не оборачивайся. Оно сзади.",
    };

    private static readonly string[] TygydykPhrases =
    {
        "ТЫГЫДЫК-ТЫГЫДЫК-ТЫГЫДЫК!!!",
        "Ночной марафон! Всем разойтись!",
        "Скорость — моё второе имя!",
        "Я не бегу. Я патрулирую. БЫСТРО.",
    };

    private static readonly string[] NightTygydykPhrases =
    {
        "3 ЧАСА НОЧИ! ТЫГЫДЫК ПО РАСПИСАНИЮ!",
        "Все спят?! ОТЛИЧНО! ТЫГЫДЫК!!!",
    };

    private static readonly string[] PetPhrases =
    {
        "Мурррр! Ещё почеши!",
        "*тарахтит как трактор*",
        "Мя! Мне нравится!",
        "Так и быть, можешь гладить.",
        "За ушком! Нет, за другим!",
    };

    private static readonly string[] EatPhrases =
    {
        "Ням-ням-ням!",
        "*хрустит рыбкой*",
        "А добавка будет?",
        "Вкуснотища! Ты лучший человек.",
    };

    private static readonly string[] PlayPhrases =
    {
        "*катает клубочек*",
        "Клубок, сдавайся!",
        "Я запутался. Но всё равно победил.",
    };

    private static readonly string[] ChasePhrases =
    {
        "СТОЯТЬ! Это моя мышь!",
        "Режим охотника: ВКЛ.",
        "Тыгыдык за добычей!!!",
    };

    private static readonly string[] CatchPhrases =
    {
        "Поймал! Я великий охотник!",
        "Охота удалась. Горжусь собой.",
        "Мышь поймана. Все могут спать спокойно.",
    };

    private static readonly string[] EscapePhrases =
    {
        "Ушла… Но я почти поймал!",
        "Это была тренировка. Я поддавался.",
    };

    private static readonly string[] ButterflyPhrases =
    {
        "Ккккк… бабочка…",
        "*стрекочет зубами*",
    };

    private static readonly string[] ButterflyGonePhrases =
    {
        "Бабочка: 1, котик: 0.",
        "Я просто её отпустил. Я добрый.",
    };

    private static readonly string[] LyingPhrases =
    {
        "Тут теперь я живу.",
        "Это место выбрало меня.",
        "Не двигай меня. Я мебель.",
    };

    private static readonly string[] FakeFolders =
    {
        @"C:\Users\Ты\Загрузки",
        "Корзина (тут уютно)",
        @"C:\Windows\System32 (ничего не трогал, честно)",
        "Папка с мемами",
        @"D:\Секретики",
        @"C:\Program Files\Кошачьи дела",
        @"Загрузки\Новая папка (2)",
        "Архив с фотками 2019 года",
    };

    private static readonly string[] HintsLeft =
    {
        "смотри туда, где солнце заходит (левый край экрана)",
        "слева тянет сквозняком… и хвостом",
    };

    private static readonly string[] HintsRight =
    {
        "там, где солнце встаёт (правый край экрана)",
        "справа кто-то подозрительно шуршит",
    };

    private static readonly string[] HintsBottom =
    {
        "он подкопался под пол — ушки торчат снизу!",
        "смотри вниз: пол подозрительно шевелится",
    };

    #endregion

    private readonly Random _random = new();
    private readonly DispatcherTimer _animTimer;
    private IDisposable? _stateSchedule;
    private IDisposable? _bubbleHide;

    private CatState _state = CatState.Sitting;
    private CatState _afterWalk = CatState.Sitting;
    private double _x;
    private int _y;
    private double _targetX;
    private int _minX;
    private int _maxX;
    private int _direction = 1;
    private long _tick;
    private bool _ready;
    private double _scale = 1;
    private PixelRect _area;
    private int _pounceTicks;
    private bool _pounced;

    private HideSide _hideSide;
    private PixelPoint _hiddenPos;
    private string _lastHint = "";
    private ToastWindow? _toast;

    private CritterWindow? _critter;
    private CritterKind _critterKind = CritterKind.None;
    private double _critterX;
    private double _critterY;
    private int _critterDir = 1;
    private IDisposable? _critterTimeout;

    private TrayIcon? _tray;

    public MainWindow()
    {
        InitializeComponent();

        FishToy.Frame = Sprites.Fish;
        YarnToy.Frame = Sprites.Yarn;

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
        _area = screen.WorkingArea;
        _scale = screen.Scaling;
        var windowWidth = (int)(Width * _scale);
        var windowHeight = (int)(Height * _scale);

        _minX = _area.X;
        _maxX = _area.Right - windowWidth;
        _y = _area.Bottom - windowHeight;
        _x = _area.X + (_area.Width - windowWidth) / 2.0;
        Position = new PixelPoint((int)_x, _y);

        SetupTray();

        _ready = true;
        _animTimer.Start();
        ScheduleNextDecision(1.0);
        ShowPhrase("Мяу! Я теперь живу на твоём экране.");

        // Демо-режим для быстрой проверки сценариев: KOTIK_DEMO=hide|mouse|butterfly|feed|yarn
        var demo = Environment.GetEnvironmentVariable("KOTIK_DEMO");
        if (!string.IsNullOrEmpty(demo))
        {
            DispatcherTimer.RunOnce(() => Dispatcher.UIThread.Post(() => RunDemo(demo)), TimeSpan.FromSeconds(3));
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _critter?.Close();
        _toast?.Close();
        base.OnClosed(e);
    }

    private void RunDemo(string demo)
    {
        switch (demo)
        {
            case "hide": StartHideAndSeek(); break;
            case "mouse": StartMouseChase(); break;
            case "butterfly": StartButterfly(); break;
            case "feed": FeedCat(); break;
            case "yarn": GiveYarn(); break;
        }
    }

    // ---------- Главный цикл ----------

    private void OnAnimTick(object? sender, EventArgs e)
    {
        if (!_ready)
        {
            return;
        }

        _tick++;

        if (_state == CatState.Hiding)
        {
            Position = _hiddenPos;
            // Иногда котик не выдерживает и мяукает из укрытия — выдаёт себя
            if (!Bubble.IsVisible && _random.Next(200) == 0)
            {
                ShowPhrase("*тихое мяу из укрытия*");
            }
            UpdateCatVisual();
            PositionBubble();
            return;
        }

        // Если котика перетащили мышкой — продолжаем с нового места
        _x = Position.X;

        MoveCat();
        UpdateCritter();

        if (_pounceTicks > 0)
        {
            _pounceTicks--;
        }

        _x = Math.Clamp(_x, _minX, _maxX);
        var pounceOffset = _pounceTicks > 0 ? (int)(52 * _scale) : 0;
        Position = new PixelPoint((int)_x, _y - pounceOffset);

        if (!Bubble.IsVisible && _random.Next(75) == 0)
        {
            ShowPhrase(PhraseForState());
        }

        YarnToy.RenderTransform = _state == CatState.Playing
            ? new TranslateTransform(Math.Sin(_tick * 0.9) * 4, 0)
            : null;

        UpdateCatVisual();
        PositionBubble();
    }

    private void MoveCat()
    {
        switch (_state)
        {
            case CatState.Walking:
            {
                _x += 4 * _direction;
                if ((_direction > 0 && _x >= _targetX) || (_direction < 0 && _x <= _targetX))
                {
                    _x = _targetX;
                    EnterState(_afterWalk);
                }
                break;
            }
            case CatState.Tygydyk:
            {
                _x += 26 * _direction;
                if (_x <= _minX || _x >= _maxX)
                {
                    _direction = -_direction;
                    _x = Math.Clamp(_x, _minX, _maxX);
                }
                break;
            }
            case CatState.ChasingMouse when _critterKind == CritterKind.Mouse:
            {
                var catCenter = _x + (int)(Width * _scale) / 2.0;
                var mouseCenter = _critterX + 40;
                _direction = mouseCenter >= catCenter ? 1 : -1;
                _x += 22 * _direction;

                if (Math.Abs(mouseCenter - catCenter) < 70 * _scale)
                {
                    CatchMouse();
                }
                break;
            }
            case CatState.WatchingButterfly when _critterKind == CritterKind.Butterfly:
            {
                var catCenter = _x + (int)(Width * _scale) / 2.0;
                _direction = _critterX >= catCenter ? 1 : -1;

                if (!_pounced && Math.Abs(_critterX - catCenter) < 150 * _scale)
                {
                    _pounced = true;
                    _pounceTicks = 4;
                    ShowPhrase("Хоп!");
                }
                break;
            }
        }
    }

    // ---------- Зверьки (мышка и бабочка) ----------

    private CritterWindow EnsureCritter()
    {
        if (_critter == null)
        {
            _critter = new CritterWindow();
        }
        return _critter;
    }

    private void StartMouseChase()
    {
        CancelCritter();
        var critter = EnsureCritter();

        _critterKind = CritterKind.Mouse;
        _critterDir = _random.Next(2) == 0 ? 1 : -1;
        _critterX = _critterDir > 0 ? _area.X - 90 : _area.Right + 10;
        _critterY = _area.Bottom - (int)(7 * 5 * _scale) - 4;

        critter.Art.Frame = Sprites.Mouse1;
        critter.Art.FlipX = _critterDir < 0;
        critter.Position = new PixelPoint((int)_critterX, (int)_critterY);
        critter.Show();

        _state = CatState.ChasingMouse;
        _stateSchedule?.Dispose();
        ShowPhrase(ChasePhrases[_random.Next(ChasePhrases.Length)]);

        _critterTimeout?.Dispose();
        _critterTimeout = DispatcherTimer.RunOnce(
            () => Dispatcher.UIThread.Post(() => EndMouseChase(caught: false)),
            TimeSpan.FromSeconds(18));
    }

    private void StartButterfly()
    {
        CancelCritter();
        var critter = EnsureCritter();

        _critterKind = CritterKind.Butterfly;
        _critterDir = _random.Next(2) == 0 ? 1 : -1;
        _critterX = _critterDir > 0 ? _area.X - 50 : _area.Right + 10;
        _critterY = _area.Bottom - (int)(300 * _scale);

        critter.Art.Frame = Sprites.Butterfly1;
        critter.Position = new PixelPoint((int)_critterX, (int)_critterY);
        critter.Show();

        _state = CatState.WatchingButterfly;
        _pounced = false;
        _stateSchedule?.Dispose();
        ShowPhrase(ButterflyPhrases[_random.Next(ButterflyPhrases.Length)]);

        _critterTimeout?.Dispose();
        _critterTimeout = DispatcherTimer.RunOnce(
            () => Dispatcher.UIThread.Post(EndButterfly),
            TimeSpan.FromSeconds(25));
    }

    private void UpdateCritter()
    {
        if (_critter == null || _critterKind == CritterKind.None)
        {
            return;
        }

        switch (_critterKind)
        {
            case CritterKind.Mouse:
            {
                _critterX += 17 * _critterDir;
                _critter.Art.Frame = _tick % 2 == 0 ? Sprites.Mouse1 : Sprites.Mouse2;
                _critter.Art.FlipX = _critterDir < 0;
                _critter.Position = new PixelPoint((int)_critterX, (int)_critterY);

                if (_critterX < _area.X - 120 || _critterX > _area.Right + 120)
                {
                    EndMouseChase(caught: false);
                }
                break;
            }
            case CritterKind.Butterfly:
            {
                _critterX += 9 * _critterDir;
                var wave = Math.Sin(_tick * 0.35) * 45 * _scale;
                _critter.Art.Frame = (_tick / 2) % 2 == 0 ? Sprites.Butterfly1 : Sprites.Butterfly2;
                _critter.Art.FlipX = false;
                _critter.Position = new PixelPoint((int)_critterX, (int)(_critterY + wave));

                if (_critterX < _area.X - 80 || _critterX > _area.Right + 80)
                {
                    EndButterfly();
                }
                break;
            }
        }
    }

    private void CatchMouse()
    {
        _critterTimeout?.Dispose();
        _critterKind = CritterKind.GiftMouse;
        ShowPhrase(CatchPhrases[_random.Next(CatchPhrases.Length)]);

        if (_critter != null)
        {
            // Пойманная мышка остаётся лежать «подарком»
            _critter.Art.Frame = Sprites.MouseGift;
            _critter.Position = new PixelPoint((int)_critterX, (int)_critterY);

            ShowToast("🎁 Подарок!", "Котик принёс тебе мышку. Он очень старался. Скажи «спасибо».");

            DispatcherTimer.RunOnce(() => Dispatcher.UIThread.Post(() =>
            {
                if (_critterKind == CritterKind.GiftMouse)
                {
                    CancelCritter();
                }
            }), TimeSpan.FromSeconds(9));
        }

        EnterState(CatState.Sitting);
    }

    private void EndMouseChase(bool caught)
    {
        if (_critterKind != CritterKind.Mouse)
        {
            return;
        }
        CancelCritter();
        if (!caught)
        {
            ShowPhrase(EscapePhrases[_random.Next(EscapePhrases.Length)]);
        }
        EnterState(CatState.Sitting);
    }

    private void EndButterfly()
    {
        if (_critterKind != CritterKind.Butterfly)
        {
            return;
        }
        CancelCritter();
        ShowPhrase(ButterflyGonePhrases[_random.Next(ButterflyGonePhrases.Length)]);
        EnterState(CatState.Sitting);
    }

    private void CancelCritter()
    {
        _critterTimeout?.Dispose();
        _critterKind = CritterKind.None;
        _critter?.Hide();
    }

    // ---------- Прятки ----------

    private void StartHideAndSeek()
    {
        if (_state == CatState.Hiding)
        {
            return;
        }
        CancelCritter();
        HideToys();

        _hideSide = (HideSide)_random.Next(3);
        ShowPhrase("Я прячусь! Попробуй найди меня!");

        var edgeX = _hideSide switch
        {
            HideSide.Left => _minX,
            HideSide.Right => _maxX,
            _ => _minX + _random.NextDouble() * (_maxX - _minX),
        };
        StartWalk(edgeX, CatState.Hiding);
    }

    private void ApplyHidePosition()
    {
        // Окно остаётся на экране, а спрайт котика сдвигается за его край
        // и обрезается — снаружи торчит только кусочек мордочки или ушки.
        const double sliver = 38;

        switch (_hideSide)
        {
            case HideSide.Left:
                _hiddenPos = new PixelPoint(_minX, _y);
                Canvas.SetLeft(Cat, -CatWidth + sliver);
                _direction = -1; // после зеркалирования мордочка выглядывает из-за края
                break;
            case HideSide.Right:
                _hiddenPos = new PixelPoint(_maxX, _y);
                Canvas.SetLeft(Cat, Width - sliver);
                _direction = 1;
                break;
            default:
                _hiddenPos = new PixelPoint((int)_x, _y);
                Canvas.SetTop(Cat, Height - 28);
                break;
        }

        var folder = FakeFolders[_random.Next(FakeFolders.Length)];
        var hints = _hideSide switch
        {
            HideSide.Left => HintsLeft,
            HideSide.Right => HintsRight,
            _ => HintsBottom,
        };
        _lastHint = hints[_random.Next(hints.Length)];

        ShowToast("🙈 Котик спрятался!",
            $"Агент докладывает: он в «{folder}».\nПодсказка: {_lastHint}\n(Найди его и кликни!)");
    }

    private void FoundCat()
    {
        _stateSchedule?.Dispose();
        ResetCatSpritePosition();
        _x = Math.Clamp(_hiddenPos.X, _minX, _maxX);
        Position = new PixelPoint((int)_x, _y);

        ShowPhrase(_random.Next(2) == 0 ? "МЯ! Как ты меня нашёл?!" : "Ладно, ты победил. Реванш позже!");
        ShowToast("🏆 Найден!", "Ты выиграл в прятки! Котик требует реванш. И вкусняшку.");
        EnterState(CatState.Tygydyk);
    }

    private void CatComesOutHimself()
    {
        if (_state != CatState.Hiding)
        {
            return;
        }
        ResetCatSpritePosition();
        _x = _minX + _random.NextDouble() * (_maxX - _minX);
        Position = new PixelPoint((int)_x, _y);
        ShowPhrase("Ты меня так и не нашёл! Я выиграл. 😼");
        ShowToast("😼 Котик вернулся сам", "Он считает, что выиграл в прятки. Спорить бесполезно.");
        EnterState(CatState.Sitting);
    }

    // ---------- Кормление и клубок ----------

    private void FeedCat()
    {
        if (_state == CatState.Hiding)
        {
            FoundCat();
        }
        CancelCritter();

        FishToy.IsVisible = true;
        Canvas.SetLeft(FishToy, (Width - CatWidth) / 2 - 68);
        Canvas.SetTop(FishToy, Height - 32);
        _direction = -1;

        EnterState(CatState.Eating);
        ShowPhrase(EatPhrases[_random.Next(EatPhrases.Length)]);
    }

    private void GiveYarn()
    {
        if (_state == CatState.Hiding)
        {
            FoundCat();
        }
        CancelCritter();

        YarnToy.IsVisible = true;
        Canvas.SetLeft(YarnToy, (Width + CatWidth) / 2 + 20);
        Canvas.SetTop(YarnToy, Height - 38);
        _direction = 1;

        EnterState(CatState.Playing);
        ShowPhrase(PlayPhrases[_random.Next(PlayPhrases.Length)]);
    }

    private void HideToys()
    {
        FishToy.IsVisible = false;
        YarnToy.IsVisible = false;
    }

    // ---------- Сердечки ----------

    private void SpawnHearts()
    {
        for (var i = 0; i < 3; i++)
        {
            var heart = new PixelArtControl
            {
                Frame = Sprites.Heart,
                PixelSize = 2 + _random.Next(2),
            };
            var x = (Width - CatWidth) / 2 + _random.NextDouble() * CatWidth;
            var y = Height - CatHeight - 4.0;
            Canvas.SetLeft(heart, x);
            Canvas.SetTop(heart, y);
            Scene.Children.Add(heart);

            var drift = (_random.NextDouble() - 0.5) * 30;
            var start = DateTime.Now;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
            timer.Tick += (_, _) =>
            {
                var progress = (DateTime.Now - start).TotalSeconds / 1.4;
                if (progress >= 1)
                {
                    timer.Stop();
                    Scene.Children.Remove(heart);
                    return;
                }
                Canvas.SetTop(heart, y - progress * 90);
                Canvas.SetLeft(heart, x + drift * progress);
                heart.Opacity = 1 - progress;
            };
            timer.Start();
        }
    }

    // ---------- Состояния ----------

    private void ScheduleNextDecision(double delaySeconds)
    {
        _stateSchedule?.Dispose();
        _stateSchedule = DispatcherTimer.RunOnce(
            () => Dispatcher.UIThread.Post(DecideNextActivity),
            TimeSpan.FromSeconds(delaySeconds));
    }

    private void DecideNextActivity()
    {
        HideToys();

        // Ночью (2–4 часа) — время тыгыдыка по расписанию
        var hour = DateTime.Now.Hour;
        if (hour is >= 2 and <= 4 && _random.Next(100) < 30)
        {
            EnterState(CatState.Tygydyk);
            ShowPhrase(NightTygydykPhrases[_random.Next(NightTygydykPhrases.Length)]);
            return;
        }

        var roll = _random.Next(100);
        if (roll < 22)
        {
            StartWalk(_minX + _random.NextDouble() * (_maxX - _minX), CatState.Sitting);
        }
        else if (roll < 34)
        {
            EnterState(CatState.Sitting);
        }
        else if (roll < 44)
        {
            EnterState(CatState.Washing);
        }
        else if (roll < 54)
        {
            EnterState(CatState.Sleeping);
        }
        else if (roll < 62)
        {
            EnterState(CatState.Staring);
        }
        else if (roll < 70)
        {
            EnterState(CatState.Tygydyk);
        }
        else if (roll < 76)
        {
            StartWalk(_minX + (_maxX - _minX) / 2.0, CatState.LyingCenter);
        }
        else if (roll < 84)
        {
            StartMouseChase();
        }
        else if (roll < 91)
        {
            StartButterfly();
        }
        else
        {
            StartHideAndSeek();
        }
    }

    private void StartWalk(double targetX, CatState afterWalk)
    {
        _targetX = Math.Clamp(targetX, _minX, _maxX);
        _afterWalk = afterWalk;
        _direction = _targetX >= _x ? 1 : -1;
        _state = CatState.Walking;
        _stateSchedule?.Dispose();

        if (Math.Abs(_targetX - _x) < 12)
        {
            EnterState(_afterWalk);
        }
    }

    private void EnterState(CatState state)
    {
        _state = state;

        if (state == CatState.Hiding)
        {
            ApplyHidePosition();
            _stateSchedule?.Dispose();
            _stateSchedule = DispatcherTimer.RunOnce(
                () => Dispatcher.UIThread.Post(CatComesOutHimself),
                TimeSpan.FromSeconds(40));
            return;
        }

        var duration = state switch
        {
            CatState.Sitting => 3 + _random.NextDouble() * 3,
            CatState.Washing => 3 + _random.NextDouble() * 2,
            CatState.Sleeping => 7 + _random.NextDouble() * 5,
            CatState.Staring => 3 + _random.NextDouble() * 3,
            CatState.Tygydyk => 2.8,
            CatState.Eating => 4.5,
            CatState.Playing => 6,
            CatState.LyingCenter => 6 + _random.NextDouble() * 3,
            _ => 3,
        };
        ScheduleNextDecision(duration);

        var chance = state == CatState.Tygydyk ? 100 : 55;
        if (_random.Next(100) < chance && state is not (CatState.Eating or CatState.Playing))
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
        CatState.Eating => EatPhrases[_random.Next(EatPhrases.Length)],
        CatState.Playing => PlayPhrases[_random.Next(PlayPhrases.Length)],
        CatState.ChasingMouse => ChasePhrases[_random.Next(ChasePhrases.Length)],
        CatState.WatchingButterfly => ButterflyPhrases[_random.Next(ButterflyPhrases.Length)],
        CatState.LyingCenter => LyingPhrases[_random.Next(LyingPhrases.Length)],
        _ => GenericPhrases[_random.Next(GenericPhrases.Length)],
    };

    // ---------- Внешний вид ----------

    private void UpdateCatVisual()
    {
        Cat.Frame = _state switch
        {
            CatState.Walking => (_tick / 2) % 2 == 0 ? Sprites.CatWalk1 : Sprites.CatWalk2,
            CatState.Tygydyk or CatState.ChasingMouse => _tick % 2 == 0 ? Sprites.CatWalk1 : Sprites.CatWalk2,
            CatState.Washing => (_tick / 3) % 2 == 0 ? Sprites.CatWash1 : Sprites.CatWash2,
            CatState.Sleeping or CatState.LyingCenter => Sprites.CatSleep,
            _ => Sprites.CatSit,
        };
        Cat.FlipX = _direction < 0;

        if (_state == CatState.Hiding)
        {
            return; // позиция спрайта выставлена в ApplyHidePosition
        }

        var breath = _state is CatState.Sleeping or CatState.LyingCenter && (_tick / 4) % 2 == 0 ? 2 : 0;
        Canvas.SetTop(Cat, Height - CatHeight + breath);
    }

    private void ResetCatSpritePosition()
    {
        Canvas.SetLeft(Cat, (Width - CatWidth) / 2);
        Canvas.SetTop(Cat, Height - CatHeight);
    }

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

    private void ShowToast(string title, string message)
    {
        _toast ??= new ToastWindow();
        _toast.ShowToast(title, message, _area, _scale);
    }

    // ---------- Трей ----------

    private void SetupTray()
    {
        try
        {
            _tray = new TrayIcon
            {
                Icon = new WindowIcon(CreateCatBitmap()),
                ToolTipText = "Пиксельный котик",
            };

            var menu = new NativeMenu();
            AddTrayItem(menu, "Позвать котика 🐾", CallCat);
            AddTrayItem(menu, "Покормить 🐟", FeedCat);
            AddTrayItem(menu, "Дать клубок 🧶", GiveYarn);
            AddTrayItem(menu, "Прятки 🙈", StartHideAndSeek);
            AddTrayItem(menu, "Повторить подсказку 💡", RepeatHint);
            menu.Items.Add(new NativeMenuItemSeparator());
            AddTrayItem(menu, "Уйти домой (закрыть) 🏠", Close);
            _tray.Menu = menu;

            TrayIcon.SetIcons(Application.Current!, new TrayIcons { _tray });
        }
        catch
        {
            // Трей недоступен (например, headless-среда) — котик проживёт и без него
        }
    }

    private static void AddTrayItem(NativeMenu menu, string header, Action action)
    {
        var item = new NativeMenuItem(header);
        item.Click += (_, _) => action();
        menu.Items.Add(item);
    }

    private static WriteableBitmap CreateCatBitmap()
    {
        var frame = Sprites.CatSit;
        var width = 0;
        foreach (var row in frame)
        {
            width = Math.Max(width, row.Length);
        }

        var bitmap = new WriteableBitmap(
            new PixelSize(width, frame.Length),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Premul);

        using var fb = bitmap.Lock();
        for (var yRow = 0; yRow < frame.Length; yRow++)
        {
            var row = frame[yRow];
            for (var xCol = 0; xCol < row.Length; xCol++)
            {
                if (!PixelArtControl.Colors.TryGetValue(row[xCol], out var color))
                {
                    continue;
                }
                var value = color.B | (color.G << 8) | (color.R << 16) | (0xFF << 24);
                Marshal.WriteInt32(fb.Address + yRow * fb.RowBytes + xCol * 4, unchecked((int)value));
            }
        }
        return bitmap;
    }

    private void CallCat()
    {
        if (_state == CatState.Hiding)
        {
            ShowToast("🙈 Он в прятках!", "Так нечестно. Ищи давай! Подсказка: " + _lastHint);
            return;
        }
        StartWalk(_minX + (_maxX - _minX) / 2.0, CatState.Sitting);
        ShowPhrase("Иду-иду! Мяу!");
    }

    private void RepeatHint()
    {
        if (_state == CatState.Hiding)
        {
            ShowToast("💡 Подсказка", _lastHint + "\n(Найди котика и кликни по нему!)");
        }
        else
        {
            ShowToast("🐾 Котик не прячется", "Он вон там. Просто посмотри вниз экрана.");
        }
    }

    // ---------- Ввод ----------

    private void OnCatPressed(object? sender, PointerPressedEventArgs e)
    {
        var point = e.GetCurrentPoint(this);
        if (!point.Properties.IsLeftButtonPressed)
        {
            return; // правая кнопка — контекстное меню
        }

        if (_state == CatState.Hiding)
        {
            FoundCat();
            e.Handled = true;
            return;
        }

        if (_state == CatState.Sleeping)
        {
            ShowPhrase("Мя?! Я вообще-то спал!");
            DecideNextActivity();
        }
        else
        {
            ShowPhrase(PetPhrases[_random.Next(PetPhrases.Length)]);
            SpawnHearts();
        }

        BeginMoveDrag(e);
        e.Handled = true;
    }

    private void OnPetMenu(object? sender, RoutedEventArgs e)
    {
        ShowPhrase(PetPhrases[_random.Next(PetPhrases.Length)]);
        SpawnHearts();
    }

    private void OnFeedMenu(object? sender, RoutedEventArgs e) => FeedCat();

    private void OnYarnMenu(object? sender, RoutedEventArgs e) => GiveYarn();

    private void OnHideMenu(object? sender, RoutedEventArgs e) => StartHideAndSeek();

    private void OnTygydykMenu(object? sender, RoutedEventArgs e) => EnterState(CatState.Tygydyk);

    private void OnSleepMenu(object? sender, RoutedEventArgs e) => EnterState(CatState.Sleeping);

    private void OnCloseMenu(object? sender, RoutedEventArgs e)
    {
        ShowPhrase("Мяу! Пока-пока!");
        DispatcherTimer.RunOnce(() => Dispatcher.UIThread.Post(Close), TimeSpan.FromSeconds(1.2));
    }
}
