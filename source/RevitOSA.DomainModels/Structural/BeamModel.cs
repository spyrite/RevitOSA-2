using RevitOSA.Common.Extensions;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Модель балки Revit.
///     Содержит параметры балки, геометрию и связанные элементы (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class BeamModel(Element elem) : RebarHostModel(elem)
{
    private BeamGeometry? _geometry;

    /// <summary>
    ///     Балка Revit (FamilyInstance).
    /// </summary>
    public FamilyInstance Beam { get; } = elem is FamilyInstance fi
        ? fi
        : throw new System.ArgumentException("Элемент не является балкой", nameof(elem));

    /// <summary>
    ///     Геометрия балки.
    /// </summary>
    public override BeamGeometry Geometry => _geometry ??= new BeamGeometry(Beam);

    /// <summary>
    ///     Длина балки (INSTANCE_LENGTH_PARAM).
    /// </summary>
    public double Length => Geometry.Dims.L1;

    /// <summary>
    ///     Длина подрезки (STRUCTURAL_FRAME_CUT_LENGTH).
    /// </summary>
    public double CutLength => Geometry.Dims.L2;

    /// <summary>
    ///     Высота сечения.
    /// </summary>
    public double Height => Geometry.Dims.H;

    /// <summary>
    ///     Ширина сечения.
    /// </summary>
    public double Width => Geometry.Dims.B;

    /// <summary>
    ///     Смещение по Y.
    /// </summary>
    public double OffsetY => Geometry.Dims.OffsetY;

    /// <summary>
    ///     Смещение по Z.
    /// </summary>
    public double OffsetZ => Geometry.Dims.OffsetZ;

    /// <summary>
    ///     Id уровня балки.
    /// </summary>
    public ElementId LevelId => Geometry.LvlIds.Base;

    /// <summary>
    ///     Уровень балки.
    /// </summary>
    public Level? Level => Doc.GetElement(LevelId) as Level;

    /// <summary>
    ///     Тип семейства балки.
    /// </summary>
    public FamilySymbol FamilySymbol => Beam.Symbol;

    /// <summary>
    ///     Название типа балки.
    /// </summary>
    public string? TypeName => FamilySymbol.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM)?.AsString();

    /// <summary>
    ///     Марка балки.
    /// </summary>
    public string? Mark => GetString(BuiltInParameter.ALL_MODEL_MARK);

    /// <summary>
    ///     Зона (общий параметр p_Identity_Zone).
    /// </summary>
    public new string? Zone => Beam.get_Parameter(ParameterGuids.p_Identity_Zone)?.AsString();

    /// <summary>
    ///     Блок/секция (общий параметр p_Identity_Section).
    /// </summary>
    public new string? Section => Beam.get_Parameter(ParameterGuids.p_Identity_Section)?.AsString();

    /// <summary>
    ///     Класс бетона (проектный параметр pp_BClass).
    /// </summary>
    public new string? BClass
    {
        get
        {
            if (!Beam.IsParameterExistAndHasValue(ParameterNames.pp_BClass)) return null;
            Parameter par = Beam.GetParameters(ParameterNames.pp_BClass)[0];
            return par.AsString();
        }
    }
}
