using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Extensions;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;

namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Базовая модель армированного хоста (стена, колонна, балка, плита, перегородка).
///     Содержит параметры идентификации, геометрию и данные армирования (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public abstract class RebarHostModel(Element elem) : ElementModelBase(elem)
{
    private RebarHostData? _hostData;

    /// <summary>
    ///     Геометрия хоста. Переопределяется в конкретных моделях (ковариантный возврат).
    /// </summary>
    public abstract GeometryBase Geometry { get; }

    /// <summary>
    ///     Данные армирования хоста (null, если хост не поддерживает армирование).
    /// </summary>
    public RebarHostData? HostData => _hostData ??= RebarHostData.IsValidHost(Element)
        ? RebarHostData.GetRebarHostData(Element)
        : null;

    /// <summary>
    ///     Флаг, является ли хост армированным.
    /// </summary>
    public bool IsReinforced => HostData != null &&
        (HostData.GetRebarsInHost().Count > 0 ||
         HostData.GetRebarContainersInHost().Count > 0 ||
         HostData.GetAreaReinforcementsInHost().Count > 0);

    /// <summary>
    ///     Стержни арматуры в хосте.
    /// </summary>
    public IList<Rebar> Rebars => HostData?.GetRebarsInHost() ?? [];

    /// <summary>
    ///     Контейнеры арматуры в хосте.
    /// </summary>
    public IList<RebarContainer> RebarContainers => HostData?.GetRebarContainersInHost() ?? [];

    /// <summary>
    ///     Площадное армирование в хосте.
    /// </summary>
    public IList<AreaReinforcement> AreaReinforcements => HostData?.GetAreaReinforcementsInHost() ?? [];

    /// <summary>
    ///     Марка хоста (ALL_MODEL_MARK).
    /// </summary>
    public string? HostMark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Id стадии создания хоста.
    /// </summary>
    public ElementId PhaseId => Element.get_Parameter(BuiltInParameter.PHASE_CREATED)?.AsElementId()
                                ?? ElementId.InvalidElementId;

    /// <summary>
    ///     Зона (общий параметр p_Identity_Zone).
    /// </summary>
    public virtual string? Zone => Element.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();

    /// <summary>
    ///     Блок/секция (общий параметр p_Identity_Section).
    /// </summary>
    public virtual string? Section => Element.get_Parameter(ParameterGuids.p_Identity_Section)?.AsString();

    /// <summary>
    ///     Класс бетона (проектный параметр pp_BClass).
    /// </summary>
    public virtual string? BClass
    {
        get
        {
            if (!Element.IsParameterExistAndHasValue(ParameterNames.pp_BClass)) return null;
            Parameter par = Element.GetParameters(ParameterNames.pp_BClass)[0];
            return par.AsString();
        }
    }

    /// <summary>
    ///     BoundingBox элемента.
    /// </summary>
    public BoundingBoxXYZ? BoundingBox => Element.get_BoundingBox(null);

    /// <summary>
    ///     Location элемента.
    /// </summary>
    public Location? Location => Element.Location;
}
