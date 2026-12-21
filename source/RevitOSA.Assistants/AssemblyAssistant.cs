using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.References;
using RevitOSA.Common.Tools;
using RevitOSA.Common.Extractors;

namespace RevitOSA.Assistants;

/// <summary>
///     Ассистент работы со сборками (AssemblyInstance).
///     Работает на транзакциях. Справочники (ElemMarkDescriptions) — из Common.
/// </summary>
public static class AssemblyAssistant
{
    /// <summary>
    ///     Список Id существующих типов сборок.
    /// </summary>
    private static List<ElementId>? _existAssemblyTypeIds;

    /// <summary>
    ///     Список имён существующих типов сборок.
    /// </summary>
    private static List<string>? _existAssemblyTypeNames;

    /// <summary>
    ///     Создаёт сборку из субкомпонентов FamilyInstance.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="sourceInst">Исходный FamilyInstance.</param>
    /// <returns>Созданная сборка или null.</returns>
    public static AssemblyInstance? CreateAIFromFamilyInstanceComponents(Document doc, FamilyInstance sourceInst)
    {
        List<ElementId> memberIds = ExtractingTools.ExtractFamilyInstanceSubComponents(doc, sourceInst);
        if (memberIds.Count == 0) return null;

        ElementId categoryId = doc.GetElement(memberIds[0])?.Category?.Id ?? ElementId.InvalidElementId;
        return AssemblyInstance.Create(doc, memberIds, categoryId);
    }

    /// <summary>
    ///     Создаёт сборку из FamilyInstance с прикреплёнными компонентами.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="sourceInst">Исходный FamilyInstance.</param>
    /// <returns>Созданная сборка или null.</returns>
    public static AssemblyInstance? CreateAIFromFamilyInstanceWithAttachedComponents(Document doc, FamilyInstance sourceInst)
    {
        ElementId categoryId = sourceInst.Category?.Id ?? ElementId.InvalidElementId;
        AssemblyInstance? ai = AssemblyInstance.Create(doc, [sourceInst.Id], categoryId);
        if (ai is null) return null;

        Solid? sourceSolid = GeometryTools.GetSolid(sourceInst, false);
        if (sourceSolid is null) return ai;

        // Упрощённая версия: без ProgrammingServices.TempGraphicTools
        // В полной версии здесь был бы поиск прикреплённых компонентов через Solid intersection
        return ai;
    }

    /// <summary>
    ///     Вычисляет массу сборки (арматура + элементы с параметром p_Mass).
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="ai">Сборка.</param>
    /// <returns>Масса в кг.</returns>
    public static double CalculateMass(Document doc, AssemblyInstance ai)
    {
        double mass = 0;
        foreach (ElementId elemId in ai.GetMemberIds())
        {
            Element? elem = doc.GetElement(elemId);
            if (elem is null) continue;

            if (elem is Rebar rebar)
                mass += 7850 * (rebar.Volume * System.Math.Pow(304.8, 3)) / System.Math.Pow(10, 9);
            else if (ElementParametersReader.IsParameterExistAndHasValue(elem, ParameterGuids.p_Mass.ToString()))
                mass += elem.get_Parameter(ParameterGuids.p_Mass)?.AsDouble() ?? 0;
        }
        return mass;
    }

    /// <summary>
    ///     Устанавливает параметры сборки (количество, масса, рабочий набор).
    /// </summary>
    /// <param name="ai">Сборка.</param>
    /// <param name="userWorksetIntIds">Список Id рабочих наборов [сборки, бетон, арматура, закладные].</param>
    public static void SetAIParameters(AssemblyInstance ai, List<int>? userWorksetIntIds = null)
    {
        Document doc = ai.Document;
        ai.get_Parameter(ParameterGuids.p_Amount)?.Set(1);
        ai.get_Parameter(ParameterGuids.p_Mass)?.Set(CalculateMass(doc, ai));

        if (!doc.IsWorkshared || userWorksetIntIds is null) return;

        if (userWorksetIntIds[0] != -1)
            ai.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM)?.Set(userWorksetIntIds[0]);

        foreach (Element elem in new Common.Extractors.ConcreteExtractor(doc, ai).ToElements())
        {
            if (userWorksetIntIds[1] != -1 && !elem.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).IsReadOnly)
                elem.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(userWorksetIntIds[1]);

            if (userWorksetIntIds[2] != -1 && RebarHostData.IsValidHost(elem))
            {
                RebarHostData rhd = RebarHostData.GetRebarHostData(elem);
                foreach (Rebar rebar in rhd.GetRebarsInHost())
                {
                    if (!rebar.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).IsReadOnly)
                        rebar.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(userWorksetIntIds[2]);
                }
                foreach (RebarContainer container in rhd.GetRebarContainersInHost())
                {
                    if (!container.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).IsReadOnly)
                        container.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(userWorksetIntIds[2]);
                }
            }
        }

        if (userWorksetIntIds[3] != -1)
        {
            foreach (Element elem in new ConcreteInsertExtractor(doc, ai).ToElements())
            {
                if (!elem.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).IsReadOnly)
                    elem.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(userWorksetIntIds[3]);
            }
        }
    }

    /// <summary>
    ///     Устанавливает параметры типа сборки (марка, наименование).
    /// </summary>
    /// <param name="at">Тип сборки.</param>
    /// <param name="hostMark">Марка хоста.</param>
    public static void SetATParameters(AssemblyType at, string? hostMark)
    {
        if (at.get_Parameter(ParameterGuids.p_Identity_Name) is null || string.IsNullOrEmpty(hostMark)) return;

        at.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID)?.Set(hostMark);

        string? description = ElemMarkDescriptions.GetDescription(hostMark.Split('-').First())?.Split(';')[2];
        if (!string.IsNullOrEmpty(description))
            at.get_Parameter(ParameterGuids.p_Identity_Name)?.Set(description);
    }

    /// <summary>
    ///     Устанавливает имя типа сборки по марке хоста и листу.
    /// </summary>
    /// <param name="at">Тип сборки.</param>
    /// <param name="hostMark">Марка хоста.</param>
    /// <param name="sheetSetMark">Марка раздела листа.</param>
    public static void SetATName(AssemblyType at, string? hostMark, string? sheetSetMark)
    {
        if (_existAssemblyTypeIds is null || string.IsNullOrEmpty(hostMark) || string.IsNullOrEmpty(sheetSetMark)) return;
        if (_existAssemblyTypeIds.Contains(at.Id)) return;

        if (hostMark.Split('.').Length == 3)
            hostMark = hostMark.Split('.').First() + "." + hostMark.Split('.').Last();

        string name = sheetSetMark + "_" + hostMark;
        at.Name = name;
    }

    /// <summary>
    ///     Устанавливает имя типа сборки по заданному имени.
    /// </summary>
    /// <param name="at">Тип сборки.</param>
    /// <param name="name">Имя сборки.</param>
    public static void SetATName(AssemblyType at, string? name)
    {
        if (string.IsNullOrEmpty(name)) return;
        UpdateExistAssemblyTypeList(at.Document);
        if (_existAssemblyTypeNames?.Contains(name) == true) return;

        at.Name = name;
    }

    /// <summary>
    ///     Устанавливает хост для сборки (только если сборка состоит только из арматуры).
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="ai">Сборка.</param>
    /// <param name="host">Элемент-хост.</param>
    public static void SetAIToHost(Document doc, AssemblyInstance ai, Element host)
    {
        if (!Common.Tools.AssemblyTools.IsAIConsistOfRebarOnly(ai) || !RebarHostData.IsValidHost(host)) return;

        foreach (ElementId subId in ai.GetMemberIds())
        {
            if (doc.GetElement(subId) is Rebar rebar)
                rebar.SetHostId(doc, host.Id);
        }
    }

    /// <summary>
    ///     Обновляет список существующих типов сборок в документе.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    public static void UpdateExistAssemblyTypeList(Document doc)
    {
        _existAssemblyTypeIds = [.. new FilteredElementCollector(doc).OfClass(typeof(AssemblyType)).ToElementIds()];
        _existAssemblyTypeNames = [.. new FilteredElementCollector(doc)
            .OfClass(typeof(AssemblyType))
            .Cast<AssemblyType>()
            .Select(at => at.get_Parameter(BuiltInParameter.ALL_MODEL_TYPE_NAME)?.AsString() ?? "")];
    }
}
