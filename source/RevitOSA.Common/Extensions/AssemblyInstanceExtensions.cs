using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
namespace RevitOSA.Common.Extensions;

/// <summary>
///     Extension-методы для AssemblyInstance.
///     Заменяют старые статические методы из AssemblyTools.
///     Лист: зависит только от Revit API.
/// </summary>
public static class AssemblyInstanceExtensions
{
    /// <summary>
    ///     Проверяет, состоит ли сборка только из арматурных стержней.
    /// </summary>
    /// <param name="ai">Сборка.</param>
    /// <returns>true, если сборка состоит только из арматуры.</returns>
    public static bool ConsistsOfRebarOnly(this AssemblyInstance ai)
    {
        Document doc = ai.Document;
        foreach (ElementId id in ai.GetMemberIds())
        {
            if (doc.GetElement(id) is not Rebar) return false;
        }
        return true;
    }
}
