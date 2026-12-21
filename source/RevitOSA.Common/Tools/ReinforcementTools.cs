using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Тип режима анкеровки/нахлёстки арматуры.
///     Лист: зависит только от .NET.
/// </summary>
public enum AnchorMode
{
    /// <summary>Сжатая анкерная длина.</summary>
    AnchorCompress,
    /// <summary>Растянутая анкерная длина.</summary>
    AnchorTense,
    /// <summary>Сжатая длина нахлёстки.</summary>
    OverlapCompress,
    /// <summary>Растянутая длина нахлёстки.</summary>
    OverlapTense
}

/// <summary>
///     Расчётные формулы армирования: диаметр загиба и длина анкеровки/нахлёстки
///     по СП 63.13330 (бетонные конструкции). Чистая математика, без Revit API.
///     Лист: зависит только от .NET.
/// </summary>
public static class ReinforcementTools
{
    private static readonly Dictionary<string, double> RbtValues = new()
    {
        { "B15", 0.75 }, { "B20", 0.9 }, { "B25", 1.05 }, { "B30", 1.15 },
        { "B35", 1.3 }, { "B40", 1.4 }, { "B45", 1.5 }
    };

    private static readonly Dictionary<string, double> RsValues = new()
    {
        { "A240", 210 }, { "A400", 340 }, { "A500", 435 }
    };

    private static readonly Dictionary<AnchorMode, double> Alpha12Values = new()
    {
        { AnchorMode.AnchorCompress, 0.75 }, { AnchorMode.AnchorTense, 1.0 },
        { AnchorMode.OverlapCompress, 0.9 }, { AnchorMode.OverlapTense, 1.2 }
    };

    /// <summary>
    ///     Вычисляет диаметр загиба арматурного стержня по классу арматуры и диаметру.
    ///     Правила: А240: 2.5d (&lt;20мм) / 4d (≥20мм); остальные: 5d / 8d.
    /// </summary>
    /// <param name="d">Диаметр стержня в футах (внутренние единицы Revit).</param>
    /// <param name="rClass">Класс арматуры (например, "A500").</param>
    /// <returns>Диаметр загиба в футах.</returns>
    public static double ComputeBendDiameter(double d, string rClass)
    {
        double dMm = Math.Round(d * 304.8);
        double db = rClass == "A240"
            ? (dMm < 20 ? 2.5 * d : 4 * d)
            : (dMm < 20 ? 5 * d : 8 * d);
        return db;
    }

    /// <summary>
    ///     Вычисляет расчётную длину анкеровки или нахлёстки стержня.
    ///     Формула: lan = α12 · l0an, где l0an = (Rs · As) / (Rbond · us),
    ///     Rbond = Rbt · 2.5 · 1. Результат округляется вверх до 10 мм.
    ///     Минимум: max(0.3·l0an, 15d, 200мм, lan).
    /// </summary>
    /// <param name="d">Диаметр стержня в футах.</param>
    /// <param name="bClass">Класс бетона (например, "B25").</param>
    /// <param name="rClass">Класс арматуры (например, "A500").</param>
    /// <param name="ancMode">Режим анкеровки/нахлёстки.</param>
    /// <returns>Длина в футах, округлённая вверх до 10 мм.</returns>
    public static double ComputeAorOVLength(double d, string bClass, string rClass, AnchorMode ancMode)
    {
        double l0an = ComputeBaseAnchorLength(d, bClass, rClass);
        double lan = Alpha12Values[ancMode] * l0an;
        List<double> values = [0.3 * l0an, 15 * d, 200.0 / 304.8, lan];
        double roundedLan = Math.Ceiling(values.Max() * 304.8 / 10) * 10 / 304.8;
        return roundedLan;
    }

    /// <summary>
    ///     Базовая длина анкеровки l0an = (Rs · As) / (Rbond · us).
    /// </summary>
    /// <param name="d">Диаметр стержня в футах.</param>
    /// <param name="bClass">Класс бетона.</param>
    /// <param name="rClass">Класс арматуры.</param>
    /// <returns>Базовая длина анкеровки в футах.</returns>
    private static double ComputeBaseAnchorLength(double d, string bClass, string rClass)
    {
        double Rbt = RbtValues[bClass];
        double Rs = RsValues[rClass];
        double Rbond = Rbt * 2.5 * 1;
        double As = (Math.PI * Math.Pow(d, 2)) / 4;
        double us = Math.PI * d;
        return (Rs * As) / (Rbond * us);
    }
}
