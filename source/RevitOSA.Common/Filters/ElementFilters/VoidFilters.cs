using Autodesk.Revit.DB;

namespace RevitOSA.Common.Filters.ElementFilters;

/// <summary>
///     Фильтры проёмов (окна, двери). Зависит только от Revit API.
/// </summary>
public static class VoidFilters
{
    public static readonly ElementFilter Windows = new LogicalAndFilter(
        new ElementClassFilter(typeof(FamilyInstance)),
        new ElementCategoryFilter(BuiltInCategory.OST_Windows));

    public static readonly ElementFilter Doors = new LogicalAndFilter(
        new ElementClassFilter(typeof(FamilyInstance)),
        new ElementCategoryFilter(BuiltInCategory.OST_Doors));

    public static readonly ElementFilter Union = new LogicalOrFilter([Windows, Doors]);
}
