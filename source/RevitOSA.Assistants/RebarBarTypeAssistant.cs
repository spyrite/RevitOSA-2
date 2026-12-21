using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Tools;

namespace RevitOSA.Assistants;

/// <summary>
///     Ассистент типов арматурных стержней (RebarBarType).
///     Ищет существующий тип по диаметру/классу/загибу/погонным метрам,
///     либо создаёт новый в транзакции. Зависит от ReinforcementTools (Common).
/// </summary>
public static class RebarBarTypeAssistant
{
    private static readonly List<BuiltInParameter> BuiltInParameterNames =
    [
        BuiltInParameter.MATERIAL_ID_PARAM,
        BuiltInParameter.REBAR_BAR_DIAMETER,
        BuiltInParameter.REBAR_BAR_STIRRUP_BEND_DIAMETER,
        BuiltInParameter.REBAR_BAR_STYLE,
        BuiltInParameter.REBAR_STANDARD_BEND_DIAMETER,
        BuiltInParameter.REBAR_STANDARD_HOOK_BEND_DIAMETER,
        BuiltInParameter.SYMBOL_NAME_PARAM,
        BuiltInParameter.REBAR_BAR_DEFORMATION_TYPE,
        BuiltInParameter.REBAR_MODEL_BAR_DIAMETER
    ];

    private static readonly List<string> UserParameterNames =
    [
        "1П_Размер_В погонных метрах",
        "1П_Арм_Класс",
        "1П_Обозначение",
        "1П_Наименование",
        "1П_Арм_Семейство"
    ];

    /// <summary>
    ///     Возвращает существующий тип арматурного стержня с заданными параметрами,
    ///     либо создаёт новый в транзакции.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="d1">Диаметр стержня в футах.</param>
    /// <param name="d2">Диаметр загиба в футах (0 = вычислить автоматически).</param>
    /// <param name="rClass">Класс арматуры (например, "A500").</param>
    /// <param name="inRM">Флаг учёта в погонных метрах.</param>
    /// <returns>Созданный или найденный RebarBarType.</returns>
    public static RebarBarType GetOrCreateRebarBarType(Document doc, double d1, double d2, string rClass, bool inRM)
    {
        foreach (RebarBarType barType in new FilteredElementCollector(doc)
                     .OfClass(typeof(RebarBarType)).Cast<RebarBarType>())
        {
            string? currentName = barType.get_Parameter(BuiltInParameterNames[6])?.AsString();
            if (currentName == null) continue;
            double currentD = Math.Round(barType.get_Parameter(BuiltInParameterNames[1]).AsDouble() * 304.8);
            double currentDBend = Math.Round(barType.get_Parameter(BuiltInParameterNames[2]).AsDouble() * 304.8);
            bool currentInRM = barType.GetParameters(UserParameterNames[0]).Count > 0
                && barType.GetParameters(UserParameterNames[0])[0].HasValue
                && barType.GetParameters(UserParameterNames[0])[0].AsInteger() == 1;
            bool bendCondition = d2 <= 0 || currentDBend == Math.Round(d2 * 304.8);
            if (currentName.Contains(rClass)
                && currentD == Math.Round(d1 * 304.8)
                && currentInRM == inRM
                && int.TryParse(currentName.Split('_').Last(), out _)
                && bendCondition)
            {
                return barType;
            }
        }

        RebarBarType newBarType;
        using (Transaction tx = new(doc))
        {
            tx.Start("Создание нового типа арматурного стержня");
            newBarType = RebarBarType.Create(doc);
            string suffix = string.Empty;
            if (d2 > 0) suffix += "_Загиб D" + (int)Math.Round(d2 * 304.8);
            if (inRM) suffix += "_ПМ";
            newBarType.Name = (int)Math.Round(d1 * 304.8) + "-" + rClass + suffix;
            SetRebarBarTypeParameters(doc, newBarType, d1, d2, rClass, inRM);
            tx.Commit();
        }
        return newBarType;
    }

    /// <summary>
    ///     Заполняет параметры нового типа арматурного стержня:
    ///     диаметр, загиб, материал, подкатегорию, пользовательские параметры.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="barType">Созданный тип арматурного стержня.</param>
    /// <param name="d1">Диаметр стержня в футах.</param>
    /// <param name="d2">Диаметр загиба в футах (0 = вычислить по классу).</param>
    /// <param name="rClass">Класс арматуры.</param>
    /// <param name="inRM">Флаг учёта в погонных метрах.</param>
    private static void SetRebarBarTypeParameters(Document doc, RebarBarType barType, double d1, double d2, string rClass, bool inRM)
    {
        List<string> values =
        [
            (inRM ? 1 : 0).ToString(),
            rClass.Split('А').Last().Split('С').First(),
            "ГОСТ 34028-2016",
            rClass,
            "0"
        ];
        for (int i = 0; i < values.Count; i++)
        {
            if (barType.GetParameters(UserParameterNames[i]).Count > 0)
                barType.GetParameters(UserParameterNames[i])[0].SetValueString(values[i]);
        }

        barType.get_Parameter(BuiltInParameterNames[7])?.Set(rClass == "A240" ? 1 : 0);
        barType.get_Parameter(BuiltInParameterNames[1])?.Set(d1);
        barType.get_Parameter(BuiltInParameterNames[8])?.Set(d1);

        double db = d2 > 0 ? d2 : ReinforcementTools.ComputeBendDiameter(d1, rClass);
        barType.get_Parameter(BuiltInParameterNames[2])?.Set(db);
        barType.get_Parameter(BuiltInParameterNames[4])?.Set(db);
        barType.get_Parameter(BuiltInParameterNames[5])?.Set(db);

        int dMm = (int)Math.Round(d1 * 304.8);
        ElementId? materialId = new FilteredElementCollector(doc).OfClass(typeof(Material))
            .Cast<Material>()
            .Where(m => m.Name.StartsWith("Арматура D")
                        && int.TryParse(m.Name.Split('D').Last(), out int n) && n == dMm)
            .Select(m => m.Id)
            .FirstOrDefault();
        if (materialId != null && materialId != ElementId.InvalidElementId)
            barType.get_Parameter(BuiltInParameterNames[0])?.Set(materialId);

        ElementId? subCatId = Category.GetCategory(doc, BuiltInCategory.OST_Rebar)?.SubCategories
            .Cast<Category>()
            .Where(c => c.Name == "D" + dMm)
            .Select(c => c.Id)
            .FirstOrDefault();
        if (subCatId != null && subCatId != ElementId.InvalidElementId)
            barType.get_Parameter(BuiltInParameterNames[3])?.Set(subCatId);
    }
}
