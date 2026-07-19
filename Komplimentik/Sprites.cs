namespace Komplimentik;

/// <summary>
/// Пиксельные спрайты. Символы: K — контур, O — рыжий, S — полоски, W — белый,
/// P — нос, E — глаза, остальные — цвета декораций. Точка — прозрачно.
/// Кот смотрит вправо; для движения влево спрайт зеркалится.
/// </summary>
public static class Sprites
{
    public static readonly string[] CatWalk1 =
    {
        "..............KK.....KK...",
        ".............KOOK...KOOK..",
        ".............KOOOK.KOOOK..",
        ".............KOOOKKKOOOK..",
        ".KK..........KOOOOOOOOOK..",
        ".KOK.........KOEOOOOOEOK..",
        "..KOK........KOOOWPWOOOK..",
        "..KOK........KOOOWWWOOOK..",
        "...KOK........KOOOOOOOK...",
        "....KKKKKKKKKKKKKKKKKKK...",
        "...KOOOOOOOOOOOOOOOOOOK...",
        "...KOSSOOOOSSOOOOSSOOOK...",
        "...KOOOOOOOOOOOOOOOOOOK...",
        "...KOOSSOOOOSSOOOOSSOOK...",
        "....KOOOOOOOOOOOOOOOOK....",
        "....KOOK.........KOOK.....",
        "....KOOK.........KOOK.....",
        "....KKKK.........KKKK.....",
    };

    public static readonly string[] CatWalk2 =
    {
        "..............KK.....KK...",
        ".............KOOK...KOOK..",
        ".............KOOOK.KOOOK..",
        ".............KOOOKKKOOOK..",
        "..KK.........KOOOOOOOOOK..",
        "..KOK........KOEOOOOOEOK..",
        "...KOK.......KOOOWPWOOOK..",
        "...KOK.......KOOOWWWOOOK..",
        "....KOK.......KOOOOOOOK...",
        "....KKKKKKKKKKKKKKKKKKK...",
        "...KOOOOOOOOOOOOOOOOOOK...",
        "...KOSSOOOOSSOOOOSSOOOK...",
        "...KOOOOOOOOOOOOOOOOOOK...",
        "...KOOSSOOOOSSOOOOSSOOK...",
        "....KOOOOOOOOOOOOOOOOK....",
        "......KOOK.....KOOK.......",
        "......KOOK.....KOOK.......",
        "......KKKK.....KKKK.......",
    };

    public static readonly string[] CatSit =
    {
        "..............KK.....KK...",
        ".............KOOK...KOOK..",
        ".............KOOOK.KOOOK..",
        ".............KOOOKKKOOOK..",
        ".............KOOOOOOOOOK..",
        ".............KOEOOOOOEOK..",
        ".............KOOOWPWOOOK..",
        ".............KOOOWWWOOOK..",
        "..............KOOOOOOOK...",
        "..............KKKKKKKKK...",
        ".........KKKKKOOOOOOOOK...",
        "........KOOOOOOOOOOOOOK...",
        ".......KOSSOOOOOOOOOOOK...",
        ".......KOOOOOOOOOOOOOOK...",
        ".......KOSSOOOOOOOOOOOK...",
        ".......KOOOOOOOOOWWWOOK...",
        ".......KOOOOOOOOWWWWWOK...",
        ".......KKKKKKKKKKKKKKKK...",
    };

    public static readonly string[] CatWash1 =
    {
        "..............KK.....KK...",
        ".............KOOK...KOOK..",
        ".............KOOOK.KOOOK..",
        ".............KOOOKKKOOOK..",
        ".............KOOOOOOOOOK..",
        ".............KOEOOOOOEOK..",
        ".............KOOOWPWOOOK..",
        ".............KOOOWWWOOOK..",
        "..............KOOOOOOOK...",
        "..............KKKKKKKKK...",
        ".........KKKKKOOOOOOWWK...",
        "........KOOOOOOOOOOOWWK...",
        ".......KOSSOOOOOOOOOOOK...",
        ".......KOOOOOOOOOOOOOOK...",
        ".......KOSSOOOOOOOOOOOK...",
        ".......KOOOOOOOOOWWWOOK...",
        ".......KOOOOOOOOWWWWWOK...",
        ".......KKKKKKKKKKKKKKKK...",
    };

    public static readonly string[] CatWash2 =
    {
        "..............KK.....KK...",
        ".............KOOK...KOOK..",
        ".............KOOOK.KOOOK..",
        ".............KOOOKKKOOOK..",
        ".............KOOOOOOOOOK..",
        ".............KOEOOOOOEOK..",
        ".............KOOOWPWOOOK..",
        ".............KOOOWWWOOOK..",
        "..............KOOOOOOOK...",
        "..............KKKKKKKKK...",
        ".........KKKKKOOOOOOOOK...",
        "........KOOOOOOOOOOOWWK...",
        ".......KOSSOOOOOOOOOWWK...",
        ".......KOOOOOOOOOOOOOOK...",
        ".......KOSSOOOOOOOOOOOK...",
        ".......KOOOOOOOOOWWWOOK...",
        ".......KOOOOOOOOWWWWWOK...",
        ".......KKKKKKKKKKKKKKKK...",
    };

    public static readonly string[] CatSleep =
    {
        "..........................",
        "..........................",
        "..........................",
        "..........................",
        "..........................",
        "..........................",
        "..........................",
        "...............KK..KK.....",
        "..............KOOOOOOK....",
        "......KKKKKKKKOOOOOOOK....",
        ".....KOOOOOOOOOOOOOOOK....",
        "....KOOOOOOOOOOEEOEEOK....",
        "....KOOOOOOOOOOOOPOOOK....",
        "....KOSSOOOOSSOOOOSSOK....",
        ".....KOOOOOOOOOOOOOOK.....",
        "......KSSOOOOOOOOSSK......",
        ".......KKKKKKKKKKKK.......",
        "..........................",
    };

    public static readonly string[] WindowDecor =
    {
        "KKKKKKKKKKKKKKKK",
        "KBBBBBBBKBBBBBBK",
        "KBBYYBBBKBBBBBBK",
        "KBYYYYBBKBBWWWBK",
        "KBBYYBBBKBWWWWBK",
        "KBBBBBBBKBBBBBBK",
        "KKKKKKKKKKKKKKKK",
        "KBBBBBBBKBBBBBBK",
        "KBBBBBBBKBBWWBBK",
        "KBBWWBBBKBBBBBBK",
        "KBBBBBBBKBBBBBBK",
        "KKKKKKKKKKKKKKKK",
    };

    public static readonly string[] Plant =
    {
        "....GG....",
        "..GGggGG..",
        ".GggGGggG.",
        ".GGgggGGG.",
        "..GGgGG...",
        "....GG....",
        "....KK....",
        "...KTTK...",
        "..KTTTTK..",
        "..KTTTTK..",
        "..KTTTTK..",
        "...KKKK...",
    };

    public static readonly string[] Yarn =
    {
        "..KKKK..",
        ".KRRRRK.",
        "KRrRRrRK",
        "KRRrrRRK",
        "KRrRRrRK",
        ".KRRRRK.",
        "..KKKK..",
    };

    public static readonly string[] Bowl =
    {
        ".KKKKKKKKKK.",
        "KbMMMMMMMMbK",
        "KbbbbbbbbbbK",
        ".KbbbbbbbbK.",
        "..KKKKKKKK..",
    };

    // Мышка бежит вправо, хвост слева
    public static readonly string[] Mouse1 =
    {
        ".........KK.....",
        "........KAAK....",
        "......KKAAAAK...",
        "KKK..KAAAAAAAEK.",
        "...KKAAAAAAAAKP.",
        "..KAAAAAAAAAAK..",
        "..KAK.KAK..KAK..",
    };

    public static readonly string[] Mouse2 =
    {
        ".........KK.....",
        "........KAAK....",
        "......KKAAAAK...",
        "KKK..KAAAAAAAEK.",
        "...KKAAAAAAAAKP.",
        "..KAAAAAAAAAAK..",
        "...KAK..KAK.KAK.",
    };

    // «Подарок»: мышка лапками кверху
    public static readonly string[] MouseGift =
    {
        "..KAK.KAK..KAK..",
        "..KAAAAAAAAAAK..",
        "...KKAAAAAAAAKP.",
        "KKK..KAAAAAAAKK.",
        "......KKAAAAK...",
        "........KAAK....",
        ".........KK.....",
    };

    public static readonly string[] Butterfly1 =
    {
        "VV...VV",
        "VVV.VVV",
        ".VVKVV.",
        ".vVKVv.",
        "..vKv..",
    };

    public static readonly string[] Butterfly2 =
    {
        ".......",
        ".V...V.",
        ".VVKVV.",
        "vVVKVVv",
        ".v.K.v.",
    };

    public static readonly string[] Fish =
    {
        "...KKKKK.....",
        "..KOOOOOK..K.",
        ".KOEOOOOOKKK.",
        ".KOOOOOOOKKK.",
        "..KOOOOOK..K.",
        "...KKKKK.....",
    };

    public static readonly string[] Heart =
    {
        ".RR.RR.",
        "RRRRRRR",
        "RRRRRRR",
        ".RRRRR.",
        "..RRR..",
        "...R...",
    };

    public static readonly string[] PeekEars =
    {
        ".KK...KK.",
        "KOOK.KOOK",
        "KOOOKOOOK",
        "KOOOOOOOK",
        "KOEOOEOOK",
        "KOOPOOOOK",
    };

    public static readonly string[] PeekFace =
    {
        "KK.....",
        "OOK....",
        "OOOK...",
        "OOOOK..",
        "EOOOK..",
        "OPOOK..",
        "WWOOK..",
    };

    public static readonly string[] CursorToy =
    {
        "K........",
        "KK.......",
        "KWK......",
        "KWWK.....",
        "KWWWK....",
        "KWWWWK...",
        "KWWWWWK..",
        "KWWKKKKK.",
        "KWK......",
        "KK.......",
    };
}
