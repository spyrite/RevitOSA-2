using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Filters;
using RevitOSA.Common.Filters.ElementFilters;
using RevitOSA.Common.References;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RevitOSA.DomainModels.Drawings;

/// <summary>
///     Модель вида Revit (только чтение).
///     Содержит параметры вида, геометрию crop box, функциональный тип, основную марку элемента и коллекторы элементов вида.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class ViewModel : ElementModelBase
{
    private ViewFunctionalType _functionalType = ViewFunctionalType.Unknow;
    private string? _elemMark;
    private string? _viewportSheetName;
    private CropBoxData? _cropBox;
    private ViewCollectors? _collectors;

    /// <summary>
    ///     Вид Revit.
    /// </summary>
    public View View { get; }

    /// <summary>
    ///     Имя вида.
    /// </summary>
    public string Name => View.Name;

    /// <summary>
    ///     Масштаб вида.
    /// </summary>
    public int Scale => View.Scale;

    /// <summary>
    ///     Уровень вида (для планов).
    /// </summary>
    public Level? Level => View is ViewPlan viewPlan ? viewPlan.GenLevel : null;

    /// <summary>
    ///     Направления локальной системы координат вида.
    /// </summary>
    public GeometryBase.Directions Dirs { get; }

    /// <summary>
    ///     Crop box вида (ленивое вычисление).
    /// </summary>
    public CropBoxData CropBox => _cropBox ??= new CropBoxData(View, Dirs);

    /// <summary>
    ///     Коллекторы элементов вида (ленивое вычисление).
    /// </summary>
    public ViewCollectors Collectors => _collectors ??= new ViewCollectors(View);

    /// <summary>
    ///     Функциональный тип вида (определяется по имени через ViewNameStrings).
    /// </summary>
    public ViewFunctionalType FunctionalType
    {
        get
        {
            if (_functionalType == ViewFunctionalType.Unknow) IdentifyViewFunctionalType();
            return _functionalType;
        }
    }

    /// <summary>
    ///     Основная марка элемента на виде (определяется по ElemMarkDescriptions).
    /// </summary>
    public string? ElemMark
    {
        get
        {
            _elemMark ??= GetMainElementMark();
            return _elemMark;
        }
    }

    /// <summary>
    ///     Имя листа, на котором размещён вид (VIEWPORT_SHEET_NAME).
    /// </summary>
    public string? ViewportSheetName
    {
        get
        {
            _viewportSheetName ??= View.get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NAME)?.AsString();
            return _viewportSheetName;
        }
    }

    /// <summary>
    ///     Конструктор модели вида.
    /// </summary>
    /// <param name="elem">Элемент Revit (должен быть View).</param>
    /// <exception cref="ArgumentException">Если элемент не является видом.</exception>
    public ViewModel(Element elem) : base(elem)
    {
        if (elem is not View view)
            throw new ArgumentException("Элемент не является видом", nameof(elem));

        View = view;

        Dirs = new GeometryBase.Directions
        {
            X = view.RightDirection,
            Y = view.UpDirection,
            Z = view.ViewDirection
        };
    }

    /// <summary>
    ///     Принудительно обновляет коллекторы элементов вида.
    /// </summary>
    public void RefreshCollectors()
    {
        _collectors = new ViewCollectors(View);
    }

    /// <summary>
    ///     Возвращает основную марку элемента по имени вида (lookup по ElemMarkDescriptions).
    /// </summary>
    /// <returns>Марка элемента или null.</returns>
    private string? GetMainElementMark()
    {
        foreach (string namePart in Name.Split(['_', ' ', ','], StringSplitOptions.RemoveEmptyEntries))
        {
            string prefix = namePart.Split('-').First();
            if (ElemMarkDescriptions.GetDescription(prefix) != null)
                return namePart;
        }
        return null;
    }

    /// <summary>
    ///     Идентифицирует функциональный тип вида по имени (через ViewNameStrings).
    /// </summary>
    private void IdentifyViewFunctionalType()
    {
        foreach (string namePart in Name.Split('_'))
        {
            TrySetViewFunctionalType(namePart);
            if (_functionalType != ViewFunctionalType.Unknow) return;

            foreach (string subNamePart in namePart.Split(' '))
            {
                TrySetViewFunctionalType(subNamePart);
                if (_functionalType != ViewFunctionalType.Unknow) return;
            }
        }
    }

    /// <summary>
    ///     Пытается установить функциональный тип вида по подстроке имени.
    /// </summary>
    /// <param name="sourceString">Подстрока имени вида.</param>
    private void TrySetViewFunctionalType(string sourceString)
    {
        if (ViewNameStrings.GeneralArrangements.Contains(sourceString)
            && !ViewNameStrings.Sections.Contains(sourceString)
            && !ViewNameStrings.Details.Contains(sourceString))
            _functionalType = ViewFunctionalType.GeneralArrangement;
        else if (ViewNameStrings.GeneralArrangements.Contains(sourceString)
                 && ViewNameStrings.Sections.Contains(sourceString))
            _functionalType = ViewFunctionalType.GeneralArrangementSection;
        else if (ViewNameStrings.GeneralArrangements.Contains(sourceString)
                 && ViewNameStrings.Details.Contains(sourceString))
            _functionalType = ViewFunctionalType.GeneralArrangementDetail;
        else if (ViewNameStrings.Formworks.Contains(sourceString)
                 && !ViewNameStrings.Sections.Contains(sourceString)
                 && !ViewNameStrings.Details.Contains(sourceString))
            _functionalType = ViewFunctionalType.Formwork;
        else if (ViewNameStrings.Formworks.Contains(sourceString)
                 && ViewNameStrings.Sections.Contains(sourceString))
            _functionalType = ViewFunctionalType.FormworkSection;
        else if (ViewNameStrings.Formworks.Contains(sourceString)
                 && ViewNameStrings.Details.Contains(sourceString))
            _functionalType = ViewFunctionalType.FormworkDetail;
        else if (ViewNameStrings.Reinforcement.Contains(sourceString)
                 && !ViewNameStrings.Sections.Contains(sourceString)
                 && !ViewNameStrings.Details.Contains(sourceString))
            _functionalType = ViewFunctionalType.Reinforcement;
        else if (ViewNameStrings.Reinforcement.Contains(sourceString)
                 && ViewNameStrings.Sections.Contains(sourceString))
            _functionalType = ViewFunctionalType.ReinforcementSection;
        else if (ViewNameStrings.Reinforcement.Contains(sourceString)
                 && ViewNameStrings.Details.Contains(sourceString))
            _functionalType = ViewFunctionalType.ReinforcementDetail;
    }

    /// <summary>
    ///     Флаг, нужно ли скрыть пузырьки сетки на виде (для негоризонтальных разрезов без слова "Разрез").
    /// </summary>
    /// <returns>true, если нужно скрыть.</returns>
    public bool ShouldHideGridBubbles()
    {
        bool condition1 = !Dirs.Z.IsAlmostEqualTo(XYZ.BasisZ) && !Dirs.Z.IsAlmostEqualTo(-XYZ.BasisZ);
        bool condition2 = !Name.Contains("Разрез");
        return condition1 && condition2;
    }

    /// <summary>
    ///     Коллекторы элементов вида по категориям (ленивое вычисление).
    ///     Лист: зависит только от Revit API и Common.
    /// </summary>
    public class ViewCollectors
    {
        /// <summary>
        ///     Плиты вида.
        /// </summary>
        public FilteredElementCollector Floors { get; }

        /// <summary>
        ///     Колонны вида.
        /// </summary>
        public FilteredElementCollector Columns { get; }

        /// <summary>
        ///     Стены вида.
        /// </summary>
        public FilteredElementCollector Walls { get; }

        /// <summary>
        ///     Балки вида.
        /// </summary>
        public FilteredElementCollector Beams { get; }

        /// <summary>
        ///     Лестницы вида.
        /// </summary>
        public FilteredElementCollector Stairs { get; }

        /// <summary>
        ///     Фундаменты вида.
        /// </summary>
        public FilteredElementCollector Foundations { get; }

        /// <summary>
        ///    Generic-модели вида.
        /// </summary>
        public FilteredElementCollector GenericModels { get; }

        /// <summary>
        ///     Объединённый коллектор всех конструктивных элементов вида.
        /// </summary>
        public FilteredElementCollector Union { get; }

        /// <summary>
        ///     Арматурные стержни вида.
        /// </summary>
        public FilteredElementCollector Rebars { get; }

        /// <summary>
        ///     Арматурные контейнеры вида.
        /// </summary>
        public FilteredElementCollector Containers { get; }

        /// <summary>
        ///     Сетки вида.
        /// </summary>
        public FilteredElementCollector Grids { get; }

        /// <summary>
        ///     Конструктор коллекторов вида.
        /// </summary>
        /// <param name="view">Вид Revit.</param>
        public ViewCollectors(View view)
        {
            Document doc = view.Document;
            ElementId viewId = view.Id;

            Floors = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Floors);
            Columns = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Columns);
            Walls = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Walls);
            Beams = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Beams);
            Stairs = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Stairs);
            Foundations = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Foundations);
            GenericModels = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.GMs);
            Union = new FilteredElementCollector(doc, viewId).WherePasses(StructureElementFilters.Union);
            Rebars = new FilteredElementCollector(doc, viewId).WherePasses(RebarFilters.RebarsExtended);
            Containers = new FilteredElementCollector(doc, viewId).WherePasses(RebarFilters.Containers);
            Grids = new FilteredElementCollector(doc, viewId).OfClass(typeof(Grid));
        }
    }

    /// <summary>
    ///     Данные crop box вида (размеры, линии, точки).
    /// </summary>
    public class CropBoxData
    {
        /// <summary>
        ///     Размеры crop box (L, B, H, Diagonal).
        /// </summary>
        public BoxDimensions Dims { get; }

        /// <summary>
        ///     Точки crop box (Origin, Centroid).
        /// </summary>
        public BoxPoints Points { get; }

        /// <summary>
        ///     Линии crop box (Bot, Left, Top, Right, CentroidDepth, CentroidDepthUnbound, Diagonal).
        /// </summary>
        public BoxLines Lines { get; }

        /// <summary>
        ///     Плоскости crop box (Front, Center).
        /// </summary>
        public BoxPlanes Planes { get; }

        /// <summary>
        ///     Outline центроида crop box.
        /// </summary>
        public Outline CentroidOutline { get; }

        /// <summary>
        ///     Конструктор данных crop box.
        /// </summary>
        /// <param name="view">Вид Revit.</param>
        /// <param name="dirs">Направления локальной системы координат вида.</param>
        public CropBoxData(View view, GeometryBase.Directions dirs)
        {
            BoundingBoxXYZ box = view.CropBox;
            XYZ diagonalVec = box.Transform.OfPoint(box.Max) - box.Transform.OfPoint(box.Min);
            double diagonal = box.Min.DistanceTo(box.Max);
            XYZ origin = box.Transform.OfPoint(box.Min);
            Line diagonalLine = Line.CreateBound(box.Transform.OfPoint(box.Min), box.Transform.OfPoint(box.Max));
            XYZ centroid = diagonalLine.Evaluate(0.5, true);

            Dims = new BoxDimensions
            {
                Diagonal = diagonal,
                L = diagonal * Math.Cos(diagonalVec.AngleTo(dirs.X)),
                B = diagonal * Math.Cos(diagonalVec.AngleTo(dirs.Y)),
                H = diagonal * Math.Cos(diagonalVec.AngleTo(dirs.Z))
            };

            Points = new BoxPoints
            {
                Origin = origin,
                Centroid = centroid
            };

            Lines = new BoxLines
            {
                Diagonal = diagonalLine,
                Bot = Line.CreateBound(origin, origin + dirs.X * Dims.L),
                Left = Line.CreateBound(origin, origin + dirs.Y * Dims.B),
                CentroidDepth = Line.CreateBound(centroid - dirs.Z * Dims.H / 2, centroid + dirs.Z * Dims.H / 2),
                CentroidDepthUnbound = Line.CreateUnbound(centroid, dirs.Z)
            };

            Lines.Top = Lines.Bot.CreateTransformed(Transform.CreateTranslation(dirs.Y * Dims.B)) as Line;
            Lines.Right = Lines.Left.CreateTransformed(Transform.CreateTranslation(dirs.X * Dims.L)) as Line;

            Planes = new BoxPlanes
            {
                Front = Plane.CreateByOriginAndBasis(origin, dirs.X, dirs.Y),
                Center = Plane.CreateByOriginAndBasis(centroid, dirs.X, dirs.Y)
            };

            CentroidOutline = new Outline(centroid - dirs.Z * Dims.H / 2, centroid + dirs.Z * Dims.H / 2 + dirs.Y * 10 / 304.8);
            if (CentroidOutline.IsEmpty)
                CentroidOutline = new Outline(centroid - dirs.Z * Dims.H / 2, centroid + dirs.Z * Dims.H / 2 - dirs.Y * 10 / 304.8);
        }

        /// <summary>
        ///     Размеры crop box.
        /// </summary>
        public class BoxDimensions
        {
            public double Diagonal { get; set; }
            public double L { get; set; }
            public double B { get; set; }
            public double H { get; set; }
        }

        /// <summary>
        ///     Точки crop box.
        /// </summary>
        public class BoxPoints
        {
            public XYZ? Origin { get; set; }
            public XYZ? Centroid { get; set; }
        }

        /// <summary>
        ///     Линии crop box.
        /// </summary>
        public class BoxLines
        {
            public Line? Bot { get; set; }
            public Line? Left { get; set; }
            public Line? Top { get; set; }
            public Line? Right { get; set; }
            public Line? CentroidDepth { get; set; }
            public Line? CentroidDepthUnbound { get; set; }
            public Line? Diagonal { get; set; }
        }

        /// <summary>
        ///     Плоскости crop box.
        /// </summary>
        public class BoxPlanes
        {
            public Plane? Front { get; set; }
            public Plane? Center { get; set; }
        }
    }
}
