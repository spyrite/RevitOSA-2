using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Предикаторы состояния арматурных хостов. Зависит только от Revit API.
/// </summary>
public static class RebarHostTools
{
    public static bool IsHostIsReinforced(Element elem)
    {
        if (!RebarHostData.IsValidHost(elem))
        {
            return false;
        }

        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        List<bool> conditions =
        [
            hostData.GetRebarsInHost().Count > 0,
            hostData.GetRebarContainersInHost().Count > 0,
            hostData.GetAreaReinforcementsInHost().Count > 0
        ];
        foreach (bool condition in conditions)
        {
            if (condition)
            {
                return true;
            }
        }
        return false;
    }

    public static bool IsHostIsReinforcedWithOneRCOnly(Element elem)
    {
        if (!RebarHostData.IsValidHost(elem))
        {
            return false;
        }

        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        List<bool> conditions =
        [
            hostData.GetRebarsInHost().Count == 0,
            hostData.GetRebarContainersInHost().Count == 1,
            hostData.GetAreaReinforcementsInHost().Count == 0
        ];
        foreach (bool condition in conditions)
        {
            if (!condition)
            {
                return false;
            }
        }
        return true;
    }

    public static bool IsHostIsReinforcedWithOneRCAndDetails(Element elem)
    {
        if (!RebarHostData.IsValidHost(elem))
        {
            return false;
        }

        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        List<Rebar> nonDetailRebars =
        [
            .. hostData.GetRebarsInHost().Where(rebar =>
                !rebar.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM).AsString().Contains("Фрагмент"))
        ];
        List<bool> conditions =
        [
            nonDetailRebars.Count == 0,
            hostData.GetRebarContainersInHost().Count == 1,
            hostData.GetAreaReinforcementsInHost().Count == 0
        ];
        foreach (bool condition in conditions)
        {
            if (!condition)
            {
                return false;
            }
        }
        return true;
    }
}
