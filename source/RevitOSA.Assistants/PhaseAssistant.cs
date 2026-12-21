using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
namespace RevitOSA.Assistants;

/// <summary>
///     Ассистент установки стадии элемента по уровню (Z-значению).
///     Работает на транзакциях.
/// </summary>
public static class PhaseAssistant
{
    private static Document? _doc;
    private static List<ElementId>? _allPhaseIds;
    private static List<double>? _phaseLevelZs;

    /// <summary>
    ///     Флаг инициализации ассистента.
    /// </summary>
    public static bool IsInitialized { get; private set; }

    /// <summary>
    ///     Устанавливает стадию элемента по его Z-значению.
    ///     Стадия выбирается из списка стадий документа по диапазону Z уровней.
    /// </summary>
    /// <param name="elem">Элемент Revit.</param>
    /// <param name="elemZ">Z-значение элемента в футах (внутренние единицы).</param>
    public static void SetElemPhaseByLevel(Element elem, double elemZ)
    {
        if (!IsInitialized) Initialize(elem.Document);
        if (_doc is null || _allPhaseIds is null || _phaseLevelZs is null) return;

        ElementId? phaseId = null;
        if (elemZ <= _phaseLevelZs.First()) phaseId = _allPhaseIds.First();
        else if (elemZ > _phaseLevelZs.Last()) phaseId = _allPhaseIds.Last();
        else
        {
            for (int i = 0; i < _allPhaseIds.Count - 1; i++)
            {
                double botLevelZ = _phaseLevelZs[i];
                double topLevelZ = _phaseLevelZs[i + 1];
                if (botLevelZ <= elemZ && elemZ < topLevelZ)
                {
                    phaseId = _allPhaseIds[i];
                    break;
                }
            }
        }

        List<Parameter> phasePars = GetPhaseParameters(elem);
        foreach (Parameter phasePar in phasePars)
        {
            if (phasePar is { IsReadOnly: false } && phaseId != null)
                phasePar.Set(phaseId);
        }
    }

    /// <summary>
    ///     Инициализирует ассистент: загружает стадии и уровни документа.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    public static void Initialize(Document doc)
    {
        _doc = doc;
        _allPhaseIds = [.. new FilteredElementCollector(doc)
            .OfClass(typeof(Phase))
            .ToElementIds()
            .OrderBy(id => (doc.GetElement(id) as Phase)?.get_Parameter(BuiltInParameter.PHASE_SEQUENCE_NUMBER)?.AsInteger() ?? 0)];

        List<string> allPhaseNames = [.. _allPhaseIds
            .Select(id => (doc.GetElement(id) as Phase)?.Name ?? "")];

        _phaseLevelZs = [.. new FilteredElementCollector(doc)
            .OfClass(typeof(Level))
            .Cast<Level>()
            .Where(lvl => allPhaseNames.Contains(lvl.Name))
            .Select(lvl => Math.Round(lvl.Elevation * 304.8))
            .Distinct()
            .OrderBy(z => z)
            .Select(z => z / 304.8)];

        IsInitialized = true;
    }

    /// <summary>
    ///     Возвращает параметры стадии элемента (для Group — все непустые PHASE_CREATED подэлементов).
    /// </summary>
    /// <param name="elem">Элемент Revit.</param>
    /// <returns>Список параметров стадии.</returns>
    private static List<Parameter> GetPhaseParameters(Element elem)
    {
        if (_doc is null) return [];

        if (elem is Group group)
        {
            return [.. group.GetMemberIds()
                .Select(id => _doc.GetElement(id))
                .Where(e => e is not null)
                .Select(e => e!.get_Parameter(BuiltInParameter.PHASE_CREATED))
                .Where(p => p is { IsReadOnly: false })];
        }

        if (elem is FamilyInstance fi)
        {
            FamilyInstance? parentFI = fi.SuperComponent as FamilyInstance;
            while (parentFI is not null)
            {
                elem = parentFI;
                parentFI = parentFI.SuperComponent as FamilyInstance;
            }
        }

        Parameter? phasePar = elem.get_Parameter(BuiltInParameter.PHASE_CREATED);
        return phasePar is not null ? [phasePar] : [];
    }
}
