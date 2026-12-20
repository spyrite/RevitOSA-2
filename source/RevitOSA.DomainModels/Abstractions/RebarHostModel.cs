using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using JetBrains.Annotations;

namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Базовая модель армированного хоста (стена, колонна, балка, плита).
///     Содержит свойства для работы с армированием и связанными элементами.
///     Лист: зависит только от Revit API.
/// </summary>
public abstract class RebarHostModel(Element element) : ElementModelBase(element)
{
    /// <summary>
    ///     Данные армирования хоста (ленивое вычисление).
    /// </summary>
    private RebarHostData? _rebarHostData;

    /// <summary>
    ///     Данные армирования хоста.
    /// </summary>
    public RebarHostData? RebarHostData => _rebarHostData ??= RebarHostData.GetRebarHostData(Element);

    /// <summary>
    ///     Флаг, является ли хост армированным.
    /// </summary>
    public bool IsReinforced => RebarHostData != null &&
        (RebarHostData.GetRebarsInHost().Count > 0 ||
         RebarHostData.GetRebarContainersInHost().Count > 0 ||
         RebarHostData.GetAreaReinforcementsInHost().Count > 0);

    /// <summary>
    ///     Стержни арматуры в хосте.
    /// </summary>
    public IList<Rebar> Rebars => RebarHostData?.GetRebarsInHost() ?? [];

    /// <summary>
    ///     Контейнеры арматуры в хосте.
    /// </summary>
    public IList<RebarContainer> RebarContainers => RebarHostData?.GetRebarContainersInHost() ?? [];

    /// <summary>
    ///     Площадное армирование в хосте.
    /// </summary>
    public IList<AreaReinforcement> AreaReinforcements => RebarHostData?.GetAreaReinforcementsInHost() ?? [];

    /// <summary>
    ///     BoundingBox элемента.
    /// </summary>
    public BoundingBoxXYZ? BoundingBox => Element.get_BoundingBox(null);

    /// <summary>
    ///     Location элемента.
    /// </summary>
    public Location? Location => Element.Location;
}
