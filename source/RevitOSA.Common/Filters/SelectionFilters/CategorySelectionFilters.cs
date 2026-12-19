using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using RevitOSA.Common.Filters.ElementFilters;

namespace RevitOSA.Common.Filters.SelectionFilters;

/// <summary>Разрешает выбор экземпляров загружаемых семейств.</summary>
public sealed class FamilyInstanceSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => FamilyInstanceFilters.All.PassesFilter(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор дверей или окон.</summary>
public sealed class DoorsOrWindowsSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => VoidFilters.Union.PassesFilter(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор колонн или стен.</summary>
public sealed class ColumnOrWallSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        ElementFilter filter = new LogicalOrFilter(StructureElementFilters.Columns, StructureElementFilters.Walls);
        return filter.PassesFilter(elem);
    }
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор плит перекрытия.</summary>
public sealed class FloorSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => StructureElementFilters.Floors.PassesFilter(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор стен.</summary>
public sealed class WallSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => StructureElementFilters.Walls.PassesFilter(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}

/// <summary>Разрешает выбор любых конструктивных элементов.</summary>
public sealed class StructureElementSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem) => StructureElementFilters.Union.PassesFilter(elem);
    public bool AllowReference(Reference reference, XYZ position) => false;
}
