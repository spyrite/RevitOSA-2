using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using RevitOSA.Common.Filters.ElementFilters;

namespace RevitOSA.SelectionTools.Filters;

/// <summary>
///     Разрешает выбор экземпляров загружаемых семейств.
/// </summary>
public sealed class FamilyInstanceSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return FamilyInstanceFilters.All.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор дверей или окон.
/// </summary>
public sealed class DoorsOrWindowsSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return VoidFilters.Union.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор колонн или стен.
/// </summary>
public sealed class ColumnOrWallSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return StructureElementFilters.ColumnsOrWalls.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор плит перекрытия.
/// </summary>
public sealed class FloorSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return StructureElementFilters.Floors.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор стен.
/// </summary>
public sealed class WallSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return StructureElementFilters.Walls.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор конструктивных элементов и произвольных форм (хостов).
/// </summary>
public sealed class HostSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        ElementFilter filter = new LogicalOrFilter(
            StructureElementFilters.Union,
            new ElementClassFilter(typeof(DirectShape)));
        return filter.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}

/// <summary>
///     Разрешает выбор любых конструктивных элементов.
/// </summary>
public sealed class StructureElementSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element elem)
    {
        return StructureElementFilters.Union.PassesFilter(elem);
    }

    public bool AllowReference(Reference reference, XYZ position)
    {
        return false;
    }
}
