using Autodesk.Revit.DB;

namespace RevitOSA.Common.Filters.ElementFilters;

/// <summary>
///     Фильтр экземпляров загружаемых семейств. Зависит только от Revit API.
/// </summary>
public static class FamilyInstanceFilters
{
    public static readonly ElementFilter All = new ElementClassFilter(typeof(FamilyInstance));
}
