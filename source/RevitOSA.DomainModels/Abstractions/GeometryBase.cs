using Autodesk.Revit.DB;
using RevitOSA.Common.Tools;
using System.Collections.Generic;
using System.Linq;

namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Базовый класс геометрии элемента Revit.
///     Повторяет структуру OLD GeometryCache: направления, размеры, грани, уровни, outline, base point.
///     Лист: зависит только от Revit API.
/// </summary>
public abstract class GeometryBase
{
    /// <summary>
    ///     Элемент Revit, для которого вычисляется геометрия.
    /// </summary>
    protected Element Element { get; }

    /// <summary>
    ///     Документ Revit.
    /// </summary>
    public Document Doc => Element.Document;

    /// <summary>
    ///     Фильтр отверстий (окна/двери).
    /// </summary>
    private protected static readonly ElementFilter OpeningFilter =
        new LogicalAndFilter(
            new ElementClassFilter(typeof(FamilyInstance)),
            new LogicalOrFilter(
                new ElementCategoryFilter(BuiltInCategory.OST_Windows),
                new ElementCategoryFilter(BuiltInCategory.OST_Doors)));

    /// <summary>
    ///     Проектная базовая точка документа.
    /// </summary>
    public BasePoint? BasePoint { get; }

    /// <summary>
    ///     Id уровней элемента (низ/верх/база).
    /// </summary>
    public LevelIds LvlIds { get; protected set; } = new();

    /// <summary>
    ///     Направления локальной системы координат.
    /// </summary>
    public Directions Dirs { get; protected set; } = new();

    /// <summary>
    ///     Твёрдое тело элемента. Заполняется в GetSolidData (после подключения GeometryTools).
    /// </summary>
    public Solid? Solid { get; protected set; }

    /// <summary>
    ///     Грани элемента (плоские, сгруппированные по сторонам).
    /// </summary>
    public ElemFaces Faces { get; protected set; } = new();

    /// <summary>
    ///     Безграничные грани (плоскости) элемента.
    /// </summary>
    public UnboundElemFaces UnboundFaces { get; protected set; } = new();

    /// <summary>
    ///     Размеры элемента.
    /// </summary>
    public ControlDimensions Dims { get; protected set; } = new();

    /// <summary>
    ///     Контрольные точки элемента.
    /// </summary>
    public ControlPoints? Origins { get; protected set; }

    /// <summary>
    ///     Контрольные линии элемента.
    /// </summary>
    public ControlLines? Lines { get; protected set; }

    /// <summary>
    ///     Габаритный outline элемента.
    /// </summary>
    public Outline? Outline { get; protected set; }

    /// <summary>
    ///     Конструктор геометрии от элемента.
    /// </summary>
    /// <param name="element">Элемент Revit.</param>
    /// <exception cref="ArgumentNullException">Если element равен null.</exception>
    protected GeometryBase(Element element)
    {
        Element = element ?? throw new ArgumentNullException(nameof(element));
        BasePoint = BasePoint.GetProjectBasePoint(Doc);   // статический метод Revit API
    }

    /// <summary>
    ///     Позиция проектной базовой точки (для трансформаций внутри документа).
    /// </summary>
    protected XYZ BasePointPosition => BasePoint?.Position ?? XYZ.Zero;

    /// <summary>
    ///     Вычисляет Solid через чистый GeometryTools.GetSolid и собирает первичные грани.
    /// </summary>
    public virtual void GetSolidData()
    {
        Solid = GeometryTools.GetSolid(Element, false);
        if (Solid != null) GetPrimaryFacesData();
    }

    /// <summary>
    ///     Вычисляет Solid в целевом документе (для связанных моделей) через разницу SharedPosition базовых точек.
    /// </summary>
    /// <param name="targetDoc">Целевой документ.</param>
    public virtual void GetSolidData(Document targetDoc)
    {
        Solid = GeometryTools.GetSolidInTargetDoc(Element, targetDoc);
        if (Solid != null) GetPrimaryFacesData();
    }

    /// <summary>
    ///     Собирает все плоские грани в Faces.All и UnboundFaces.All.
    /// </summary>
    private protected void GetPrimaryFacesData()
    {
        Faces = new ElemFaces { All = [] };
        foreach (Face face in Solid!.Faces)
            if (face is PlanarFace planar)
                Faces.All.Add(planar);
        UnboundFaces = new UnboundElemFaces
        {
            All = [.. Faces.All.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))]
        };
    }

    /// <summary>
    ///     Группирует грани по сторонам (Top/Bottom/Left/Right/Sides/FrontContour).
    /// </summary>
    private protected void GetExtendedFacesData()
    {
        Faces.Top = Faces.All.FindAll(f => f.FaceNormal.IsAlmostEqualTo(Dirs.Z));
        Faces.Bottom = Faces.All.FindAll(f => f.FaceNormal.IsAlmostEqualTo(-Dirs.Z));
        Faces.Left = Faces.All.FindAll(f => f.FaceNormal.IsAlmostEqualTo(-Dirs.X));
        Faces.Right = Faces.All.FindAll(f => f.FaceNormal.IsAlmostEqualTo(Dirs.X));
        Faces.SideShort = Faces.All.FindAll(f => f.FaceNormal.IsAlmostEqualTo(Dirs.X) || f.FaceNormal.IsAlmostEqualTo(-Dirs.X));
        Faces.SideLong = Faces.All.FindAll(f => f.FaceNormal.IsAlmostEqualTo(Dirs.Y) || f.FaceNormal.IsAlmostEqualTo(-Dirs.Y));
        Faces.Sides = Faces.All.FindAll(f => !f.FaceNormal.IsAlmostEqualTo(Dirs.Z) && !f.FaceNormal.IsAlmostEqualTo(-Dirs.Z));
        Faces.FrontContour = Faces.All.FindAll(f => !f.FaceNormal.IsAlmostEqualTo(Dirs.Y) && !f.FaceNormal.IsAlmostEqualTo(-Dirs.Y));

        UnboundFaces.Top = [.. Faces.Top.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.Bottom = [.. Faces.Bottom.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.Left = [.. Faces.Left.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.Right = [.. Faces.Right.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.SideShort = [.. Faces.SideShort.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.SideLong = [.. Faces.SideLong.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.Sides = [.. Faces.Sides.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
        UnboundFaces.FrontContour = [.. Faces.FrontContour.Select(f => Plane.CreateByNormalAndOrigin(f.FaceNormal, f.Origin))];
    }

    /// <summary>
    ///     Возвращает отверстия (окна/двери), связанные с элементом.
    /// </summary>
    /// <returns>Список FamilyInstance-отверстий.</returns>
    public List<FamilyInstance> GetOpenings()
        => [.. Element.GetDependentElements(OpeningFilter).Select(id => Doc.GetElement(id)).OfType<FamilyInstance>()];

    /// <summary>
    ///     Фильтрует точки-кандидаты, оставляя те, что попадают в «поле зрения» элемента
    ///     по локальной оси X в пределах половины длины. Чистый Revit API.
    /// </summary>
    /// <param name="pointCandidates">Точки-кандидаты.</param>
    /// <returns>Отфильтрованные точки (пустой список, если геометрия не вычислена).</returns>
    public List<XYZ> GetFilteredPointsInSight(List<XYZ> pointCandidates)
    {
        if (Origins?.CenterMiddleBottom == null) return [];
        Plane plane = Plane.CreateByOriginAndBasis(Origins.CenterMiddleBottom, Dirs.X, Dirs.Y);
        List<XYZ> filteredPoints = [];
        foreach (XYZ point in pointCandidates)
        {
            plane.Project(point, out UV uv, out _);
            if (uv.U > -Dims.L / 2 && uv.U < Dims.L / 2) filteredPoints.Add(point);
        }
        return filteredPoints;
    }

    /// <summary>
    ///     Структура направлений локальной системы координат.
    /// </summary>
    public struct Directions
    {
        public XYZ X { get; set; }
        public XYZ Y { get; set; }
        public XYZ Z { get; set; }
    }

    /// <summary>
    ///     Структура размеров элемента (расширенная, как в OLD).
    /// </summary>
    public struct ControlDimensions
    {
        public double L { get; set; }
        public double L1 { get; set; }
        public double L2 { get; set; }
        public double T { get; set; }
        public double H { get; set; }
        public double B { get; set; }
        public double OffsetBot { get; set; }
        public double OffsetTop { get; set; }
        public double OffsetY { get; set; }
        public double OffsetZ { get; set; }
        public double ZBot { get; set; }
        public double ZTop { get; set; }
    }

    /// <summary>
    ///     Класс контрольных точек элемента.
    /// </summary>
    public class ControlPoints
    {
        public XYZ? CenterStartBottom { get; set; }
        public XYZ? CenterMiddleBottom { get; set; }
        public XYZ? CenterEndBottom { get; set; }
        public XYZ? CenterMiddleMiddle { get; set; }
        public XYZ? CenterStartTop { get; set; }
        public XYZ? CenterMiddleTop { get; set; }
        public XYZ? CenterEndTop { get; set; }
    }

    /// <summary>
    ///     Класс контрольных линий элемента.
    /// </summary>
    public class ControlLines
    {
        public Curve? CenterBot { get; set; }
        public Curve? CenterTop { get; set; }
    }

    /// <summary>
    ///     Id уровней элемента.
    /// </summary>
    public class LevelIds
    {
        public ElementId Bot { get; set; } = ElementId.InvalidElementId;
        public ElementId Top { get; set; } = ElementId.InvalidElementId;
        public ElementId Base { get; set; } = ElementId.InvalidElementId;
    }

    /// <summary>
    ///     Плоские грани элемента, сгруппированные по сторонам.
    /// </summary>
    public class ElemFaces
    {
        public List<PlanarFace> Top { get; set; } = [];
        public List<PlanarFace> Bottom { get; set; } = [];
        public List<PlanarFace> Left { get; set; } = [];
        public List<PlanarFace> Right { get; set; } = [];
        public List<PlanarFace> SideShort { get; set; } = [];
        public List<PlanarFace> SideLong { get; set; } = [];
        public List<PlanarFace> Sides { get; set; } = [];
        public List<PlanarFace> All { get; set; } = [];
        public List<PlanarFace> FrontContour { get; set; } = [];
    }

    /// <summary>
    ///     Безграничные грани (плоскости) элемента.
    /// </summary>
    public class UnboundElemFaces
    {
        public List<Plane> Top { get; set; } = [];
        public List<Plane> Bottom { get; set; } = [];
        public List<Plane> Left { get; set; } = [];
        public List<Plane> Right { get; set; } = [];
        public List<Plane> SideShort { get; set; } = [];
        public List<Plane> SideLong { get; set; } = [];
        public List<Plane> Sides { get; set; } = [];
        public Plane? Center { get; set; }
        public List<Plane> All { get; set; } = [];
        public List<Plane> FrontContour { get; set; } = [];
    }
}
