using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Утилиты для сборок (AssemblyInstance). Зависит только от Revit API.
/// </summary>
public static class AssemblyTools
{
    public static bool IsAIConsistOfRebarOnly(AssemblyInstance ai)
    {
        Document doc = ai.Document;
        foreach (ElementId id in ai.GetMemberIds())
        {
            if (doc.GetElement(id) is not Rebar)
            {
                return false;
            }
        }
        return true;
    }
}
