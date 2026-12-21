using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace RevitOSA.Assistants;

/// <summary>
///     Суффиксы имён рабочих наборов для конструктивных элементов.
/// </summary>
public enum WorksetStructureSuffix
{
    /// <summary>Бетон.</summary>
    Concrete,
    /// <summary>Армирование.</summary>
    Reinf,
    /// <summary>Закладные детали.</summary>
    Cis,
    /// <summary>Сборки.</summary>
    Ais,
    /// <summary>Анкеровка.</summary>
    Anchors,
    /// <summary>Металлоконструкции.</summary>
    Steel,
    /// <summary>Сваи.</summary>
    Piles
}

/// <summary>
///     Ассистент рабочих наборов (Workset). Создаёт пользовательские наборы по имени,
///     в том числе с суффиксом по типу конструктивного элемента.
///     Работает на транзакциях (Workset.Create).
/// </summary>
public static class WorksetAssistant
{
    /// <summary>
    ///     Маппинг суффиксов рабочих наборов на русские названия.
    /// </summary>
    public static readonly Dictionary<WorksetStructureSuffix, string> StructureSuffixes = new()
    {
        { WorksetStructureSuffix.Reinf, "Армирование" },
        { WorksetStructureSuffix.Cis, "Закладные" },
        { WorksetStructureSuffix.Ais, "Сборки" },
        { WorksetStructureSuffix.Anchors, "Анкеровка" },
        { WorksetStructureSuffix.Steel, "Металл" },
        { WorksetStructureSuffix.Piles, "Сваи" },
        { WorksetStructureSuffix.Concrete, "Бетон" }
    };

    /// <summary>
    ///     Возвращает или создаёт пользовательский рабочий набор с префиксом фамилии пользователя.
    ///     Если фамилия не задана — возвращает -1.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="userSurname">Фамилия пользователя (из настроек).</param>
    /// <param name="suffix">Суффикс рабочего набора.</param>
    /// <returns>IntegerValue Id рабочего набора или -1, если фамилия не задана.</returns>
    public static int GetOrCreateUserWorksetBySuffix(Document doc, string userSurname, WorksetStructureSuffix suffix)
    {
        if (string.IsNullOrEmpty(userSurname)) return -1;
        string name = userSurname + "_" + StructureSuffixes[suffix];
        return GetOrCreateUserWorksetIntId(doc, name);
    }

    /// <summary>
    ///     Возвращает или создаёт пользовательский рабочий набор по имени.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="name">Имя рабочего набора.</param>
    /// <returns>IntegerValue Id рабочего набора.</returns>
    public static int GetOrCreateUserWorksetIntId(Document doc, string name)
    {
        Workset? workset = new FilteredWorksetCollector(doc)
            .OfKind(WorksetKind.UserWorkset)
            .FirstOrDefault(w => w.Name == name);
        workset ??= Workset.Create(doc, name);
        return workset.Id.IntegerValue;   // WorksetId.IntegerValue живёт во всех версиях 2023–2027
    }
}
