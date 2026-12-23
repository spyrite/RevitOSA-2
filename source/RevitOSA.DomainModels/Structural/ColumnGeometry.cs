using RevitOSA.Common.Extensions;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Геометрия колонны.
///     Воспроизводит OLD GeometryColumnCache через ParameterResolver.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class ColumnGeometry : FamilyInstanceGeometry
{
    /// <summary>
    ///     Id базового уровня колонны.
    /// </summary>
    public ElementId BaseLevelId => LvlIds.Bot;

    /// <summary>
    ///     Id верхнего уровня колонны.
    /// </summary>
    public ElementId TopLevelId => LvlIds.Top;

    /// <summary>
    ///     Конструктор геометрии колонны.
    /// </summary>
    /// <param name="column">Колонна Revit (FamilyInstance).</param>
    /// <exception cref="System.ArgumentNullException">Если column равен null.</exception>
    /// <exception cref="System.ArgumentException">Если элемент не имеет LocationPoint.</exception>
    public ColumnGeometry(FamilyInstance column) : base(column)
    {
        if (column.Location is not LocationPoint)
            throw new System.ArgumentException("Элемент не имеет LocationPoint", nameof(column));

        Parameter? parL = column.GetLengthParameter();
        double length = parL is { HasValue: true } ? parL.AsDouble() : 0;

        LvlIds = new LevelIds
        {
            Bot = column.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.AsElementId() ?? ElementId.InvalidElementId,
            Top = column.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.AsElementId() ?? ElementId.InvalidElementId,
            Base = column.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.AsElementId() ?? ElementId.InvalidElementId
        };

        double baseOffset = column.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0;
        double topOffset = column.get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_OFFSET_PARAM)?.AsDouble() ?? 0;

        Level? baseLevel = Doc.GetElement(LvlIds.Bot) as Level;
        double baseElevation = baseLevel?.Elevation ?? 0;

        Dirs = new Directions
        {
            X = column.GetTransform().BasisX,
            Y = column.GetTransform().BasisY,
            Z = XYZ.BasisZ
        };

        Dims = new ControlDimensions
        {
            L = length,
            T = Dims.B,
            B = Dims.B,
            H = Dims.H,
            OffsetBot = baseOffset,
            OffsetTop = topOffset,
            ZBot = baseElevation + baseOffset,
            ZTop = baseElevation + baseOffset + Dims.H
        };

        XYZ location = ((LocationPoint)column.Location).Point;

        Origins = new ControlPoints
        {
            CenterMiddleBottom = location + Dirs.Z * Dims.ZBot,
            CenterStartBottom = location + Dirs.Z * Dims.ZBot - Dirs.X * Dims.L / 2,
            CenterEndBottom = location + Dirs.Z * Dims.ZBot + Dirs.X * Dims.L / 2,
            CenterMiddleMiddle = location + Dirs.Z * Dims.ZBot + Dirs.Z * Dims.H / 2,
            CenterMiddleTop = location + Dirs.Z * Dims.ZBot + Dirs.Z * Dims.H,
            CenterStartTop = (location + Dirs.Z * Dims.ZBot + Dirs.Z * Dims.H) - Dirs.Z * Dims.L / 2,
            CenterEndTop = (location + Dirs.Z * Dims.ZBot + Dirs.Z * Dims.H) + Dirs.Z * Dims.L / 2
        };

        Lines = new ControlLines
        {
            CenterBot = Line.CreateBound(Origins.CenterStartBottom, Origins.CenterEndBottom),
            CenterTop = Line.CreateBound(Origins.CenterStartTop, Origins.CenterEndTop)
        };
    }
}
