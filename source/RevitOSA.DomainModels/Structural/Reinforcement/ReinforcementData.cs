using Autodesk.Revit.DB.Structure;

namespace RevitOSA.DomainModels.Structural.Reinforcement;

/// <summary>
///     DTO для построения новой арматуры. Заполняется сервисами армирования.
///     Не является моделью существующего элемента — это входные данные для Rebar.CreateFromCurves.
///     Лист: зависит только от Revit API.
/// </summary>
public struct ReinforcementData
{
    /// <summary>
    ///     Осевые линии стержня.
    /// </summary>
    public List<Curve> CenterLines { get; set; }

    /// <summary>
    ///     Смещение от базовой плоскости (для параллельных стержней).
    /// </summary>
    public double OffsetDst { get; set; }

    /// <summary>
    ///     Диаметр стержня (в футах, внутренние единицы Revit).
    /// </summary>
    public double D { get; set; }

    /// <summary>
    ///     Шаг раскладки (в футах). 0 для RebarLayoutRule.Single.
    /// </summary>
    public double Step { get; set; }

    /// <summary>
    ///     Количество стержней.
    /// </summary>
    public int N { get; set; }

    /// <summary>
    ///     Класс арматуры (например, "A500").
    /// </summary>
    public string RClass { get; set; }

    /// <summary>
    ///     Диаметр загиба (в футах). 0 если загиба нет.
    /// </summary>
    public double Bend { get; set; }

    /// <summary>
    ///     Направление раскладки.
    /// </summary>
    public XYZ Dir { get; set; }

    /// <summary>
    ///     Начальная точка (для привязки к грани).
    /// </summary>
    public XYZ StartPoint { get; set; }

    /// <summary>
    ///     Тип арматурного стержня (создаётся сервисом RebarBarTypeAssistant).
    ///     null, если тип ещё не создан.
    /// </summary>
    public RebarBarType? BarType { get; set; }

    /// <summary>
    ///     Флаг учёта в погонных метрах (из параметра BarType p_Dims_InRunningMeters).
    /// </summary>
    public bool InRunningMeters { get; set; }
}
