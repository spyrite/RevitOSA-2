using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.Tools;
namespace RevitOSA.Assistants;

/// <summary>
///     Ассистент наследования и заполнения параметров элементов.
///     Работает на транзакциях. Настройки передаются параметрами методов.
/// </summary>
public static class ElementParametersWriter
{
    /// <summary>
    ///     Наследует значения параметров от хоста к элементу.
    /// </summary>
    /// <param name="host">Элемент-хост (источник параметров).</param>
    /// <param name="elem">Элемент-приёмник.</param>
    /// <param name="inheritZone">Наследовать зону.</param>
    /// <param name="inheritSection">Наследовать блок/секцию.</param>
    /// <param name="inheritPhase">Наследовать стадию.</param>
    /// <param name="inheritMarkConstruction">Наследовать марку конструкции.</param>
    /// <param name="inheritStandartItem">Наследовать эталон.</param>
    /// <param name="inheritLevel">Наследовать этаж.</param>
    /// <param name="inheritNumberOfCol">Наследовать номер столбца.</param>
    /// <param name="defaultWorksetIntId">Id рабочего набора по умолчанию (-1 = не устанавливать).</param>
    public static void InheritValuesFromHost(
        Element host,
        Element elem,
        bool inheritZone = true,
        bool inheritSection = true,
        bool inheritPhase = true,
        bool inheritMarkConstruction = true,
        bool inheritStandartItem = true,
        bool inheritLevel = true,
        bool inheritNumberOfCol = true,
        int defaultWorksetIntId = -1)
    {

        if (inheritPhase)
            InheritParameter(host, elem, BuiltInParameter.PHASE_CREATED);

        if (inheritSection && ElementParametersReader.IsParameterExistAndHasValue(host, ParameterGuids.p_Identity_Section.ToString()))
            InheritParameterByGuid(host, elem, ParameterGuids.p_Identity_Section);

        if (inheritZone && ElementParametersReader.IsParameterExistAndHasValue(host, ParameterGuids.p_Identity_Zone.ToString()))
            InheritParameterByGuid(host, elem, ParameterGuids.p_Identity_Zone);

        if (inheritMarkConstruction)
        {
            string? hostMark = host.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.AsString();
            if (!string.IsNullOrEmpty(hostMark))
                SetParameterByGuid(elem, ParameterGuids.p_Mark_Construction, hostMark);
        }

        if (inheritStandartItem && ElementParametersReader.IsParameterExistAndHasValue(host, ParameterNames.pp_StandartItem))
            InheritParameterByName(host, elem, ParameterNames.pp_StandartItem);

        if (inheritLevel && ElementParametersReader.IsParameterExistAndHasValue(host, ParameterGuids.p_Identity_Level.ToString()))
            InheritParameterByGuid(host, elem, ParameterGuids.p_Identity_Level);

        if (inheritNumberOfCol && ElementParametersReader.IsParameterExistAndHasValue(host, ParameterNames.pp_Number_OfCol))
            InheritParameterByName(host, elem, ParameterNames.pp_Number_OfCol);

        if (defaultWorksetIntId > 0 && !elem.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).IsReadOnly)
            elem.get_Parameter(BuiltInParameter.ELEM_PARTITION_PARAM).Set(defaultWorksetIntId);
    }

    /// <summary>
    ///     Наследует параметры от хоста ко всем подэлементам (арматура, закладные, отверстия).
    /// </summary>
    /// <param name="host">Элемент-хост.</param>
    /// <param name="inheritZone">Наследовать зону.</param>
    /// <param name="inheritSection">Наследовать блок/секцию.</param>
    /// <param name="inheritPhase">Наследовать стадию.</param>
    /// <param name="inheritMarkConstruction">Наследовать марку конструкции.</param>
    /// <param name="defaultWorksetIntId">Id рабочего набора по умолчанию.</param>
    public static void InheritValuesForSubsFromHost(
        Element host,
        bool inheritZone = true,
        bool inheritSection = true,
        bool inheritPhase = true,
        bool inheritMarkConstruction = true,
        int defaultWorksetIntId = -1)
    {
        
        List<Element> subElems = GetSubElements(host);

        foreach (Element subElem in subElems)
        {
            InheritValuesFromHost(host, subElem,
                inheritZone, inheritSection, inheritPhase, inheritMarkConstruction,
                defaultWorksetIntId: defaultWorksetIntId);
        }
    }

    /// <summary>
    ///     Наследует параметры от группы ко всем её элементам.
    /// </summary>
    /// <param name="group">Группа Revit.</param>
    /// <param name="inheritZone">Наследовать зону.</param>
    /// <param name="inheritSection">Наследовать блок/секцию.</param>
    /// <param name="inheritPhase">Наследовать стадию.</param>
    /// <param name="defaultWorksetIntId">Id рабочего набора по умолчанию.</param>
    public static void InheritValuesForSubsFromGroup(
        Group group,
        bool inheritZone = true,
        bool inheritSection = true,
        bool inheritPhase = true,
        int defaultWorksetIntId = -1)
    {
        Document doc = group.Document;
        List<Element> subElems = [.. group.GetMemberIds()
            .Select(id => doc.GetElement(id))
            .Where(e => e is not null)];

        foreach (Element subElem in subElems)
        {
            InheritValuesFromHost(group, subElem,
                inheritZone, inheritSection, inheritPhase,
                defaultWorksetIntId: defaultWorksetIntId);
        }
    }

    /// <summary>
    ///     Присваивает значения параметров элемента по уровню (номер этажа, отметка).
    /// </summary>
    /// <param name="elem">Элемент Revit.</param>
    /// <param name="levelDict">Словарь уровень → номер этажа.</param>
    /// <param name="setNumberOfLevel">Устанавливать номер этажа.</param>
    /// <param name="setElevation">Устанавливать отметку.</param>
    public static void AssignValuesFromLevel(
        Element elem,
        Dictionary<ElementId, int> levelDict,
        bool setNumberOfLevel = true,
        bool setElevation = true)
    {
        Document doc = elem.Document;
        ElementId? levelId = elem.LevelId;
        if (levelId is null) return;

        if (doc.GetElement(levelId) is not Level level) return;

        if (setNumberOfLevel && levelDict.TryGetValue(levelId, out int nLvl) && nLvl != 0)
        {
            if (elem.GetParameters(ParameterNames.pp_Number_OfLevel).Count > 0)
                elem.GetParameters(ParameterNames.pp_Number_OfLevel)[0].Set(nLvl);

            List<Element> subElems = GetSubElements(elem);
            foreach (Element subElem in subElems)
            {
                if (subElem.GetParameters(ParameterNames.pp_Number_OfLevel).Count > 0)
                    subElem.GetParameters(ParameterNames.pp_Number_OfLevel)[0].Set(nLvl);
            }
        }

        if (setElevation && elem.get_Parameter(ParameterGuids.p_Dims_Elevation) is { IsReadOnly: false })
        {
            Parameter? par1 = elem.get_Parameter(BuiltInParameter.INSTANCE_SILL_HEIGHT_PARAM)
                ?? elem.get_Parameter(BuiltInParameter.GROUP_OFFSET_FROM_LEVEL);

            if (par1 is not null)
            {
                double elev = LevelElevationMM(level) / 304.8 + par1.AsDouble();
                elem.get_Parameter(ParameterGuids.p_Dims_Elevation).Set(elev);
            }
        }
    }

    /// <summary>
    ///     Заполняет словарь уровней: ElementId уровня → номер этажа.
    ///     Уровни сортируются по отметке, нумерация начинается с 1 (или с -N для подземных).
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <returns>Словарь уровень → номер этажа.</returns>
    public static Dictionary<ElementId, int> FillLevelDict(Document doc)
    {
        List<Level> levels = [.. new FilteredElementCollector(doc)
            .OfClass(typeof(Level))
            .Cast<Level>()
            .OrderBy(LevelElevationMM)];

        List<Level> levelsSub0 = [.. levels.Where(lvl => LevelElevationMM(lvl) < -500)];
        int nLvlSub0 = -levelsSub0.Count;
        int nLvl = 1;
        double currentElev = LevelElevationMM(levels.First());

        Dictionary<ElementId, int> levelDict = [];
        foreach (Level level in levels)
        {
            if (levelsSub0.Contains(level))
            {
                levelDict.Add(level.Id, nLvlSub0);
                if (level != levels.First() && Math.Abs(LevelElevationMM(level) - currentElev) > 500)
                {
                    nLvlSub0++;
                    currentElev = LevelElevationMM(level);
                }
            }
            else
            {
                levelDict.Add(level.Id, nLvl);
                if (level != levels.First() && Math.Abs(LevelElevationMM(level) - currentElev) > 500)
                {
                    nLvl++;
                    currentElev = LevelElevationMM(level);
                }
            }
        }

        return levelDict;
    }

    /// <summary>
    ///     Возвращает отметку уровня в мм.
    /// </summary>
    /// <param name="level">Уровень Revit.</param>
    /// <returns>Отметка в мм.</returns>
    private static int LevelElevationMM(Level level) => (int)Math.Round(level.Elevation * 304.8);

    /// <summary>
    ///     Возвращает подэлементы элемента (арматура, закладные, отверстия, субкомпоненты).
    /// </summary>
    /// <param name="host">Элемент-хост.</param>
    /// <returns>Список подэлементов.</returns>
    private static List<Element> GetSubElements(Element host)
    {
        Document doc = host.Document;
        List<Element> subElems = [];

        if (RebarHostData.IsValidHost(host))
        {
            RebarHostData hostData = RebarHostData.GetRebarHostData(host);
            subElems.AddRange(hostData.GetRebarsInHost());
            subElems.AddRange(hostData.GetRebarContainersInHost());
            subElems.AddRange(hostData.GetAreaReinforcementsInHost());

            foreach (AreaReinforcement ar in hostData.GetAreaReinforcementsInHost())
            {
                subElems.AddRange(ar.GetRebarInSystemIds()
                    .Select(id => doc.GetElement(id))
                    .Where(e => e is not null));
            }
        }

        if (host is FamilyInstance fi)
        {
            subElems.AddRange(fi.GetSubComponentIds()
                .Select(id => doc.GetElement(id))
                .Where(e => e is not null));
        }

        if (host is Wall wall)
        {
            subElems.AddRange(wall.FindInserts(false, false, false, false)
                .Select(id => doc.GetElement(id))
                .Where(e => e is FamilyInstance subFi && subFi.Host?.Id == wall.Id));
        }

        if (host is AssemblyInstance ai)
        {
            subElems.AddRange(ai.GetMemberIds()
                .Select(id => doc.GetElement(id))
                .Where(e => e is not null));
        }

        return subElems;
    }

    /// <summary>
    ///     Наследует BuiltInParameter от хоста к элементу.
    /// </summary>
    private static void InheritParameter(Element host, Element elem, BuiltInParameter builtInPar)
    {
        Parameter? hostPar = host.get_Parameter(builtInPar);
        Parameter? elemPar = elem.get_Parameter(builtInPar);
        if (hostPar is { HasValue: true } && elemPar is { IsReadOnly: false })
        {
            switch (elemPar.StorageType)
            {
                case StorageType.Integer: elemPar.Set(hostPar.AsInteger()); break;
                case StorageType.Double: elemPar.Set(hostPar.AsDouble()); break;
                case StorageType.String: elemPar.Set(hostPar.AsString()); break;
                case StorageType.ElementId: elemPar.Set(hostPar.AsElementId()); break;
            }
        }
    }

    /// <summary>
    ///     Наследует параметр по GUID от хоста к элементу.
    /// </summary>
    private static void InheritParameterByGuid(Element host, Element elem, Guid guid)
    {
        Parameter? hostPar = host.get_Parameter(guid);
        Parameter? elemPar = elem.get_Parameter(guid);
        if (hostPar is { HasValue: true } && elemPar is { IsReadOnly: false })
        {
            switch (elemPar.StorageType)
            {
                case StorageType.Integer: elemPar.Set(hostPar.AsInteger()); break;
                case StorageType.Double: elemPar.Set(hostPar.AsDouble()); break;
                case StorageType.String: elemPar.Set(hostPar.AsString()); break;
                case StorageType.ElementId: elemPar.Set(hostPar.AsElementId()); break;
            }
        }
    }

    /// <summary>
    ///     Наследует параметр по имени от хоста к элементу.
    /// </summary>
    private static void InheritParameterByName(Element host, Element elem, string parName)
    {
        List<Parameter> hostPars = [.. host.GetParameters(parName)];
        List<Parameter> elemPars = [.. elem.GetParameters(parName)];
        if (hostPars.Count > 0 && hostPars[0].HasValue && elemPars.Count > 0 && !elemPars[0].IsReadOnly)
        {
            switch (elemPars[0].StorageType)
            {
                case StorageType.Integer: elemPars[0].Set(hostPars[0].AsInteger()); break;
                case StorageType.Double: elemPars[0].Set(hostPars[0].AsDouble()); break;
                case StorageType.String: elemPars[0].Set(hostPars[0].AsString()); break;
                case StorageType.ElementId: elemPars[0].Set(hostPars[0].AsElementId()); break;
            }
        }
    }

    /// <summary>
    ///     Устанавливает значение параметра по GUID.
    /// </summary>
    private static void SetParameterByGuid(Element elem, Guid guid, string value)
    {
        Parameter? par = elem.get_Parameter(guid);
        if (par is { IsReadOnly: false }) par.Set(value);
    }
}
