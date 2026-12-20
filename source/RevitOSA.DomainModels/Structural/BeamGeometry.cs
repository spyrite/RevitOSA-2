using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Structural;

/// <summary>
///     Геометрия балки.
///     Воспроизводит OLD GeometryBeamCache.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class BeamGeometry : FamilyInstanceGeometry
{
    /// <summary>
    ///     Id базового уровня балки.
    /// </summary>
    public ElementId BaseLevelId => LvlIds.Base;

    /// <summary>
    ///     Конструктор геометрии балки.
    /// </summary>
    /// <param name="beam">Балка Revit (FamilyInstance).</param>
    /// <exception cref="System.ArgumentNullException">Если beam равен null.</exception>
    /// <exception cref="System.ArgumentException">Если элемент не имеет LocationCurve.</exception>
    public BeamGeometry(FamilyInstance beam) : base(beam)
    {
        if (beam.Location is not LocationCurve locationCurve)
            throw new System.ArgumentException("Элемент не имеет LocationCurve", nameof(beam));

        LvlIds = new LevelIds
        {
            Base = beam.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId() ?? ElementId.InvalidElementId
        };

        double l1 = beam.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM)?.AsDouble() ?? 0;
        double l2 = beam.get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH)?.AsDouble() ?? 0;
        double offsetY = GetOffsetY(beam);
        double offsetZ = GetOffsetZ(beam);

        Dims = new ControlDimensions
        {
            L1 = l1,
            L2 = l2,
            B = Dims.B,
            H = Dims.H,
            OffsetY = offsetY,
            OffsetZ = offsetZ
        };

        XYZ start = locationCurve.Curve.GetEndPoint(0) + Dirs.Y * offsetY + Dirs.Z * offsetZ;
        XYZ middle = locationCurve.Curve.Evaluate(0.5, true) + Dirs.Y * offsetY + Dirs.Z * offsetZ;
        XYZ end = locationCurve.Curve.GetEndPoint(1) + Dirs.Y * offsetY + Dirs.Z * offsetZ;

        Origins = new ControlPoints
        {
            CenterStartBottom = start,
            CenterMiddleBottom = middle,
            CenterEndBottom = end
        };

        Lines = new ControlLines
        {
            CenterBot = Line.CreateBound(start, end)
        };
    }

    /// <summary>
    ///     Возвращает смещение балки по оси Y с учётом выравнивания.
    /// </summary>
    /// <param name="beam">Балка Revit.</param>
    /// <returns>Смещение в футах.</returns>
    private double GetOffsetY(FamilyInstance beam)
    {
        if (Dirs.Z.IsAlmostEqualTo(XYZ.BasisZ) || Dirs.Z.IsAlmostEqualTo(-XYZ.BasisZ))
        {
            int yAlign = beam.get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.AsInteger() ?? 0;
            double yOffset = beam.get_Parameter(BuiltInParameter.Y_OFFSET_VALUE)?.AsDouble() ?? 0;
            switch (yAlign)
            {
                case 0: yOffset += Dims.B / 2; break;
                case 3: yOffset -= Dims.B / 2; break;
            }
            return yOffset;
        }
        return 0;
    }

    /// <summary>
    ///     Возвращает смещение балки по оси Z с учётом выравнивания.
    /// </summary>
    /// <param name="beam">Балка Revit.</param>
    /// <returns>Смещение в футах.</returns>
    private double GetOffsetZ(FamilyInstance beam)
    {
        if (Dirs.Z.IsAlmostEqualTo(XYZ.BasisZ) || Dirs.Z.IsAlmostEqualTo(-XYZ.BasisZ))
        {
            int zAlign = beam.get_Parameter(BuiltInParameter.Z_JUSTIFICATION)?.AsInteger() ?? 0;
            double zOffset = beam.get_Parameter(BuiltInParameter.Z_OFFSET_VALUE)?.AsDouble() ?? 0;
            switch (zAlign)
            {
                case 0: zOffset -= Dims.H; break;
                case 3: break;
                default: zOffset -= Dims.H / 2; break;
            }
            return zOffset;
        }
        return 0;
    }
}
