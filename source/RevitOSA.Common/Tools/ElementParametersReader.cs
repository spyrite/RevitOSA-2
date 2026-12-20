using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Parameters;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Чтение параметров элемента (GUID / BuiltInParameter / имя). Мутаций нет.
///     Лист: зависит только от Revit API.
/// </summary>
public static class ElementParametersReader
{
    /// <summary>
    ///     Есть ли у элемента параметр с непустым значением (по GUID-строке или имени).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="parName">GUID-строка или имя параметра.</param>
    /// <returns>true, если параметр найден и имеет значение.</returns>
    public static bool IsParameterExistAndHasValue(Element elem, string parName)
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
    ///     Значение параметра как object (длины округляются до мм).
    /// </summary>
    /// <param name="par">Параметр.</param>
    /// <param name="sourceElem">Элемент-источник (для ElementId-значений).</param>
    /// <returns>Значение или null.</returns>
    public static object? GetParameterValue(Parameter par, Element sourceElem)
    {
        switch (par.StorageType)
        {
            case StorageType.Integer: return par.AsInteger();
            case StorageType.Double:
                bool isLength = par.Definition.GetDataType() == SpecTypeId.Length;
                return Math.Round(par.AsDouble() * (isLength ? 304.8 : 1));
            case StorageType.String: return par.AsString();
            case StorageType.ElementId:
                Element? valueElem = sourceElem.Document.GetElement(par.AsElementId());
                return valueElem is ImageType it ? it.Name : par.AsElementId();
            default: return null;
        }
    }

    /// <summary>
    ///     Марка элемента по каскаду: ALL_MODEL_MARK → TYPE_MARK → p_Mark_Item → p_Mark_Construction
    ///     (плюс на Symbol для FamilyInstance / на AssemblyType для AssemblyInstance).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>Марка или null.</returns>
    public static string? GetElementMark(Element elem)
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
            string? val = GetParameterValue(par, elem) as string;
            if (!string.IsNullOrEmpty(val)) return val;
        }
        return null;
    }
}
