using System.Collections.Generic;

namespace RevitOSA.Common.References;

/// <summary>
///     Списки русских строк для идентификации функционального типа вида.
///     Лист: зависит только от .NET.
/// </summary>
public static class ViewNameStrings
{
    public static readonly List<string> GeneralArrangements =
    [
        "План",
        "План перекрытия",
        "План кровли",
        "Разрез",
        "Разрез перекрытия",
        "Разрез кровли"
    ];

    public static readonly List<string> Sections =
    [
        "Разрез",
        "Сечение",
        "Разрезка",
        "Разрезание",
        "Разрез",
        "Разрез",
        "Разрезка",
        "Сечение",
        "Разрезка",
        "Разрезание",
        "Разрез",
        "Разрез"
    ];

    public static readonly List<string> Details =
    [
        "Узел",
        "Фрагмент",
        "Детализация",
        "Детализация",
        "Деталировка",
        "Деталировка"
    ];

    public static readonly List<string> Formworks =
    [
        "Опалубочный чертёж",
        "Опалубочный план",
        "Опалубка",
        "Опалубочный чертёж",
        "Опалубочный план",
        "Опалубка"
    ];

    public static readonly List<string> Reinforcement =
    [
        "Армирование",
        "Армирование",
        "Арматурный",
        "Армирование",
        "Армирование",
        "Арматурный"
    ];
}
