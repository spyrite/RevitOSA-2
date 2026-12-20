using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Parameters;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Резолвер параметров по каскаду: GUID на экземпляре → GUID на типе → BuiltInParameter → имя.
///     Используется моделями для чтения и сервисами для записи.
///     Лист: зависит только от Revit API.
/// </summary>
public static class ParameterResolver
{
    /// <summary>
    ///     Ищет параметр по GUID сначала на экземпляре, затем на его типе.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="guid">GUID общего параметра.</param>
    /// <returns>Найденный параметр или null.</returns>
    public static Parameter? ResolveByGuid(Element elem, Guid guid)
    {
        Parameter? onInstance = elem.get_Parameter(guid);
        if (onInstance is { HasValue: true }) return onInstance;

        Element? type = elem.Document.GetElement(elem.GetTypeId());
        return type?.get_Parameter(guid);
    }

    /// <summary>
    ///     Ищет параметр по первому непустому строковому имени (экземпляр → тип).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="names">Кандидаты имён в порядке приоритета.</param>
    /// <returns>Найденный параметр или null.</returns>
    public static Parameter? ResolveByNames(Element elem, params string[] names)
    {
        Element? type = elem.Document.GetElement(elem.GetTypeId());
        foreach (string name in names)
        {
            Parameter? onInstance = FirstWithValue(elem, name);
            if (onInstance != null) return onInstance;
            Parameter? onType = type != null ? FirstWithValue(type, name) : null;
            if (onType != null) return onType;
        }
        return null;
    }

    /// <summary>
    ///     Ищет параметр по цепочке: GUID → BuiltInParameter → имена.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="guid">GUID общего параметра (или null).</param>
    /// <param name="builtIn">Резервный BuiltInParameter.</param>
    /// <param name="names">Резервные строковые имена.</param>
    /// <returns>Найденный параметр или null.</returns>
    public static Parameter? Resolve(Element elem, Guid? guid, BuiltInParameter builtIn, params string[] names)
    {
        if (guid != null)
        {
            Parameter? byGuid = ResolveByGuid(elem, guid.Value);
            if (byGuid != null) return byGuid;
        }

        Parameter? byBuiltIn = elem.get_Parameter(builtIn);
        if (byBuiltIn is { HasValue: true }) return byBuiltIn;

        return names.Length > 0 ? ResolveByNames(elem, names) : null;
    }

    /// <summary>
    ///     Резолвит высоту FamilyInstance (колонна/балка/отверстие).
    ///     Воспроизводит каскад из OLD GeometryFamilyInstanceCache.GetHBParameters.
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <returns>Параметр высоты или null.</returns>
    public static Parameter? ResolveHeight(FamilyInstance inst)
    {
        FamilySymbol sym = inst.Symbol;

        if (HasValue(inst.get_Parameter(ParameterGuids.p_Dims_Height))) return inst.get_Parameter(ParameterGuids.p_Dims_Height);
        if (HasValue(inst.get_Parameter(BuiltInParameter.GENERIC_HEIGHT))) return inst.get_Parameter(BuiltInParameter.GENERIC_HEIGHT);
        if (sym.get_Parameter(ParameterGuids.p_Dims_Height) != null) return sym.get_Parameter(ParameterGuids.p_Dims_Height);
        if (FirstWithValue(sym, "Высота двери") != null) return FirstWithValue(sym, "Высота двери");
        if (FirstWithValue(sym, "Высота балки") != null) return FirstWithValue(sym, "Высота балки");
        if (sym.get_Parameter(BuiltInParameter.GENERIC_HEIGHT) != null) return sym.get_Parameter(BuiltInParameter.GENERIC_HEIGHT);
        if (sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_HEIGHT_PARAM) != null) return sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_HEIGHT_PARAM);
        if (FirstWithValue(sym, "H") != null) return FirstWithValue(sym, "H");
        if (FirstWithValue(sym, "hw") != null) return FirstWithValue(sym, "hw");
        if (FirstWithValue(inst, "Длина") != null) return FirstWithValue(inst, "Длина");
        return FirstWithValue(sym, "b");
    }

    /// <summary>
    ///     Резолвит ширину FamilyInstance.
    ///     Воспроизводит каскад из OLD GeometryFamilyInstanceCache.GetHBParameters.
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <returns>Параметр ширины или null.</returns>
    public static Parameter? ResolveWidth(FamilyInstance inst)
    {
        FamilySymbol sym = inst.Symbol;

        if (HasValue(inst.get_Parameter(ParameterGuids.p_Dims_Width))) return inst.get_Parameter(ParameterGuids.p_Dims_Width);
        if (HasValue(inst.get_Parameter(BuiltInParameter.DOOR_WIDTH))) return inst.get_Parameter(BuiltInParameter.DOOR_WIDTH);
        if (sym.get_Parameter(ParameterGuids.p_Dims_Width) != null) return sym.get_Parameter(ParameterGuids.p_Dims_Width);
        if (FirstWithValue(sym, "Ширина балки") != null) return FirstWithValue(sym, "Ширина балки");
        if (sym.get_Parameter(BuiltInParameter.DOOR_WIDTH) != null) return sym.get_Parameter(BuiltInParameter.DOOR_WIDTH);
        if (sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_WIDTH_PARAM) != null) return sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_WIDTH_PARAM);
        if (FirstWithValue(sym, "Ширина марша") != null) return FirstWithValue(sym, "Ширина марша");
        if (FirstWithValue(inst, "Ширина") != null) return FirstWithValue(inst, "Ширина");
        if (FirstWithValue(sym, "b") != null) return FirstWithValue(sym, "b");
        return FirstWithValue(sym, "bf");
    }

    /// <summary>
    ///     Резолвит длину (размер сечения по X) FamilyInstance.
    ///     В OLD для колонны бралось из Symbol по GUID p_Dims_Length.
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <returns>Параметр длины или null.</returns>
    public static Parameter? ResolveLength(FamilyInstance inst)
    {
        Parameter? onType = inst.Symbol.get_Parameter(ParameterGuids.p_Dims_Length);
        if (onType != null) return onType;
        return ResolveByGuid(inst, ParameterGuids.p_Dims_Length);
    }

    private static bool HasValue(Parameter? parameter) => parameter is { HasValue: true };

    private static Parameter? FirstWithValue(Element elem, string name)
        => elem.GetParameters(name).FirstOrDefault(p => p.HasValue);
}
