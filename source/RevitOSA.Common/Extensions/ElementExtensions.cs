using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Parameters;
using System;
using System.Collections.Generic;
using System.Linq;
namespace RevitOSA.Common.Extensions;

/// <summary>
///     Extension-методы для Element.
///     Заменяют старые статические методы из ElementParametersReader, RebarHostTools, ConcreteExtractor.
///     Лист: зависит только от Revit API.
/// </summary>
public static class ElementExtensions
{
    /// <summary>
    ///     Проверяет наличие параметра с непустым значением (по GUID-строке или имени).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="parName">GUID-строка или имя параметра.</param>
    /// <returns>true, если параметр найден и имеет значение.</returns>
    public static bool IsParameterExistAndHasValue(this Element elem, string parName)
    {
        if (Guid.TryParse(parName, out Guid guid))
        {
            Parameter? par = elem.get_Parameter(guid);
            return par is { HasValue: true };
        }
        IList<Parameter> pars = elem.GetParameters(parName);
        return pars.Count > 0 && pars[0].HasValue;
    }

    /// <summary>
    ///     Возвращает марку элемента по каскаду: ALL_MODEL_MARK → TYPE_MARK → p_Mark_Item → p_Mark_Construction.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>Марка или null.</returns>
    public static string? GetElementMark(this Element elem)
    {
        Document doc = elem.Document;
        List<Parameter?> pars =
        [
            elem.get_Parameter(BuiltInParameter.ALL_MODEL_MARK),
            elem.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_MARK),
            elem.get_Parameter(ParameterGuids.p_Mark_Item),
            elem.get_Parameter(ParameterGuids.p_Mark_Construction)
        ];
        if (elem is FamilyInstance fi)
        {
            pars.Add(fi.Symbol.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_MARK));
            pars.Add(fi.Symbol.get_Parameter(ParameterGuids.p_Mark_Item));
            pars.Add(fi.Symbol.get_Parameter(ParameterGuids.p_Mark_Construction));
        }
        else if (elem is AssemblyInstance ai)
        {
            if (doc.GetElement(ai.GetTypeId()) is AssemblyType at)
            {
                pars.Add(at.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_MARK));
                pars.Add(at.get_Parameter(ParameterGuids.p_Mark_Item));
                pars.Add(at.get_Parameter(ParameterGuids.p_Mark_Construction));
            }
        }
        foreach (Parameter? par in pars)
        {
            if (par == null) continue;
            string? val = par.GetValue(elem) as string;
            if (!string.IsNullOrEmpty(val)) return val;
        }
        return null;
    }

    /// <summary>
    ///     Проверяет, является ли элемент железобетонным (материал начинается с "Бетон").
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>true, если элемент железобетонный.</returns>
    public static bool IsConcrete(this Element elem)
    {
        foreach (string materialName in elem.GetMaterialNames())
            if (materialName.StartsWith("Бетон")) return true;
        return false;
    }

    /// <summary>
    ///     Проверяет, является ли хост армированным.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>true, если хост армирован.</returns>
    public static bool IsReinforced(this Element elem)
    {
        if (!RebarHostData.IsValidHost(elem)) return false;
        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        return hostData.GetRebarsInHost().Count > 0
            || hostData.GetRebarContainersInHost().Count > 0
            || hostData.GetAreaReinforcementsInHost().Count > 0;
    }

    /// <summary>
    ///     Проверяет, является ли хост армированным с одним контейнером (без стержней и площадного армирования).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>true, если хост имеет только один контейнер.</returns>
    public static bool IsReinforcedWithOneRCOnly(this Element elem)
    {
        if (!RebarHostData.IsValidHost(elem)) return false;
        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        return hostData.GetRebarsInHost().Count == 0
            && hostData.GetRebarContainersInHost().Count == 1
            && hostData.GetAreaReinforcementsInHost().Count == 0;
    }

    /// <summary>
    ///     Проверяет, является ли хост армированным с одним контейнером и фрагментами.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>true, если хост имеет один контейнер и только фрагменты.</returns>
    public static bool IsReinforcedWithOneRCAndDetails(this Element elem)
    {
        if (!RebarHostData.IsValidHost(elem)) return false;
        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        List<Rebar> nonDetailRebars =
        [
            .. hostData.GetRebarsInHost().Where(rebar =>
                !rebar.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM).AsString().Contains("Фрагмент"))
        ];
        return nonDetailRebars.Count == 0
            && hostData.GetRebarContainersInHost().Count == 1
            && hostData.GetAreaReinforcementsInHost().Count == 0;
    }

    /// <summary>
    ///     Возвращает список имён материалов элемента.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>Список имён материалов.</returns>
    public static List<string> GetMaterialNames(this Element elem)
    {
        Document doc = elem.Document;
        List<string> materialNames = [];
        if (elem is HostObject)
        {
            if (doc.GetElement(elem.GetTypeId()) is HostObjAttributes elemType
                && ((elemType is WallType wallType && wallType.Kind != WallKind.Curtain)
                    || elemType is FloorType))
            {
                CompoundStructure cs = elemType.GetCompoundStructure();
                foreach (CompoundStructureLayer layer in cs.GetLayers())
                {
                    if (doc.GetElement(layer.MaterialId) is Material material)
                        materialNames.Add(material.Name);
                }
            }
        }
        else if (elem is FamilyInstance fi)
        {
            Parameter? materialParameter3 = null;
            if (fi.Symbol.GetParameters("1П_Материал").Count > 0)
                materialParameter3 = fi.Symbol.GetParameters("1П_Материал")[0];
            if (materialParameter3 == null && fi.Symbol.GetParameters("Материал").Count > 0)
                materialParameter3 = fi.Symbol.GetParameters("Материал")[0];
            Parameter? materialParameter4 = null;
            if (elem.GetParameters("1П_Материал").Count > 0)
                materialParameter4 = elem.GetParameters("1П_Материал")[0];
            if (materialParameter4 == null && elem.GetParameters("Материал").Count > 0)
                materialParameter4 = elem.GetParameters("Материал")[0];
            List<Parameter?> materialParameters =
            [
                fi.Symbol.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM),
                fi.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM),
                materialParameter3,
                materialParameter4
            ];
            foreach (Parameter? materialParameter in materialParameters)
            {
                if (materialParameter != null
                    && materialParameter.AsElementId() != ElementId.InvalidElementId)
                {
                    if (doc.GetElement(materialParameter.AsElementId()) is Material material)
                    {
                        materialNames.Add(material.Name);
                        break;
                    }
                }
            }
        }
        return materialNames;
    }

    /// <summary>
    ///     Возвращает параметр по GUID (сначала на экземпляре, затем на типе).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="guid">GUID параметра.</param>
    /// <returns>Параметр или null.</returns>
    public static Parameter? GetParameterByGuid(this Element elem, Guid guid)
    {
        Parameter? onInstance = elem.get_Parameter(guid);
        if (onInstance is { HasValue: true }) return onInstance;
        Element? type = elem.Document.GetElement(elem.GetTypeId());
        return type?.get_Parameter(guid);
    }

    /// <summary>
    ///     Возвращает параметр по первому непустому имени (сначала на экземпляре, затем на типе).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="names">Кандидаты имён в порядке приоритета.</param>
    /// <returns>Параметр или null.</returns>
    public static Parameter? GetParameterByNames(this Element elem, params string[] names)
    {
        Element? type = elem.Document.GetElement(elem.GetTypeId());
        foreach (string name in names)
        {
            Parameter? onInstance = elem.GetParameters(name).FirstOrDefault(p => p.HasValue);
            if (onInstance != null) return onInstance;
            Parameter? onType = type?.GetParameters(name).FirstOrDefault(p => p.HasValue);
            if (onType != null) return onType;
        }
        return null;
    }

    /// <summary>
    ///     Проверяет, является ли элемент закладной деталью
    ///     (FamilyInstance с именем семейства на "220_" или "261_Монтажная петля").
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>true, если элемент — закладная деталь.</returns>
    public static bool IsConcreteInsert(this Element elem) =>
        elem is FamilyInstance fi &&
        (fi.Symbol.FamilyName.StartsWith("220_") || fi.Symbol.FamilyName.StartsWith("261_Монтажная петля"));
}
