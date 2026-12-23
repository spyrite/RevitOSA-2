using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitOSA.Common.Parameters;

namespace RevitOSA.Common.Extensions;

/// <summary>
///     Extension-методы для FamilyInstance.
///     Лист: зависит только от Revit API.
/// </summary>
public static class FamilyInstanceExtensions
{
    /// <summary>
    ///     Возвращает Id всех субкомпонентов экземпляра семейства (рекурсивно, включая вложенные).
    ///     Поведение сохранено как в OLD <c>ExtractingTools.ExtractFamilyInstanceSubComponents</c>:
    ///     дубликаты Id не отсёканы (осознанно, один-в-один с оригиналом).
    ///     В OLD здесь был риск NRE — каст <c>doc.GetElement(id) as FamilyInstance</c> без null-проверки;
    ///     добавлен <c>is</c>-паттерн: не-FamilyInstance просто пропускается.
    /// </summary>
    /// <param name="inst">Экземпляр семейства-источник.</param>
    /// <returns>Список Id субкомпонентов. Пустой список, если субкомпонентов нет.</returns>
    public static List<ElementId> ExtractSubComponents(this FamilyInstance inst)
    {
        Document doc = inst.Document;
        List<ElementId> subComponentIds = [.. inst.GetSubComponentIds()];
        int i = 0;
        while (i < subComponentIds.Count)
        {
            if (doc.GetElement(subComponentIds[i]) is FamilyInstance subComponent)
                subComponentIds.AddRange(subComponent.GetSubComponentIds());
            i++;
        }
        return subComponentIds;
    }

    /// <summary>
    ///     Возвращает параметр высоты (каскад: GUID → BuiltInParameter → имена).
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <returns>Параметр высоты или null.</returns>
    public static Parameter? GetHeightParameter(this FamilyInstance inst)
    {
        FamilySymbol sym = inst.Symbol;
        if (inst.get_Parameter(ParameterGuids.p_Dims_Height) is { HasValue: true } par) return par;
        if (inst.get_Parameter(BuiltInParameter.GENERIC_HEIGHT) is { HasValue: true } par2) return par2;
        if (sym.get_Parameter(ParameterGuids.p_Dims_Height) != null) return sym.get_Parameter(ParameterGuids.p_Dims_Height);
        if (sym.GetParameters("Высота двери").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("Высота двери").First(p => p.HasValue);
        if (sym.GetParameters("Высота балки").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("Высота балки").First(p => p.HasValue);
        if (sym.get_Parameter(BuiltInParameter.GENERIC_HEIGHT) != null) return sym.get_Parameter(BuiltInParameter.GENERIC_HEIGHT);
        if (sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_HEIGHT_PARAM) != null) return sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_HEIGHT_PARAM);
        if (sym.GetParameters("H").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("H").First(p => p.HasValue);
        if (sym.GetParameters("hw").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("hw").First(p => p.HasValue);
        if (inst.GetParameters("Длина").FirstOrDefault(p => p.HasValue) != null) return inst.GetParameters("Длина").First(p => p.HasValue);
        return sym.GetParameters("b").FirstOrDefault(p => p.HasValue);
    }

    /// <summary>
    ///     Возвращает параметр ширины (каскад: GUID → BuiltInParameter → имена).
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <returns>Параметр ширины или null.</returns>
    public static Parameter? GetWidthParameter(this FamilyInstance inst)
    {
        FamilySymbol sym = inst.Symbol;
        if (inst.get_Parameter(ParameterGuids.p_Dims_Width) is { HasValue: true } par) return par;
        if (inst.get_Parameter(BuiltInParameter.DOOR_WIDTH) is { HasValue: true } par2) return par2;
        if (sym.get_Parameter(ParameterGuids.p_Dims_Width) != null) return sym.get_Parameter(ParameterGuids.p_Dims_Width);
        if (sym.GetParameters("Ширина балки").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("Ширина балки").First(p => p.HasValue);
        if (sym.get_Parameter(BuiltInParameter.DOOR_WIDTH) != null) return sym.get_Parameter(BuiltInParameter.DOOR_WIDTH);
        if (sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_WIDTH_PARAM) != null) return sym.get_Parameter(BuiltInParameter.FAMILY_ROUGH_WIDTH_PARAM);
        if (sym.GetParameters("Ширина марша").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("Ширина марша").First(p => p.HasValue);
        if (inst.GetParameters("Ширина").FirstOrDefault(p => p.HasValue) != null) return inst.GetParameters("Ширина").First(p => p.HasValue);
        if (sym.GetParameters("b").FirstOrDefault(p => p.HasValue) != null) return sym.GetParameters("b").First(p => p.HasValue);
        return sym.GetParameters("bf").FirstOrDefault(p => p.HasValue);
    }

    /// <summary>
    ///     Возвращает параметр длины (GUID на типе → GUID на экземпляре).
    /// </summary>
    /// <param name="inst">Экземпляр семейства.</param>
    /// <returns>Параметр длины или null.</returns>
    public static Parameter? GetLengthParameter(this FamilyInstance inst)
    {
        Parameter? onType = inst.Symbol.get_Parameter(ParameterGuids.p_Dims_Length);
        if (onType != null) return onType;
        return inst.GetParameterByGuid(ParameterGuids.p_Dims_Length);
    }
}
