using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace RevitOSA.Common.Assistants;

/// <summary>
///     Ассистент для работы с типами защитного слоя арматуры (RebarCoverType).
///     Лист: зависит только от Revit API.
/// </summary>
public static class RebarCoverAssistant
{
    private static readonly List<BuiltInParameter> ParameterNames =
    [
        BuiltInParameter.CLEAR_COVER,
        BuiltInParameter.CLEAR_COVER_BOTTOM,
        BuiltInParameter.CLEAR_COVER_TOP,
        BuiltInParameter.CLEAR_COVER_OTHER,
        BuiltInParameter.CLEAR_COVER_INTERIOR,
        BuiltInParameter.CLEAR_COVER_EXTERIOR
    ];

    /// <summary>
    ///     Возвращает Id существующего типа защитного слоя с заданным расстоянием,
    ///     либо создаёт новый.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="dst">Расстояние защитного слоя в футах (внутренние единицы Revit).</param>
    /// <returns>Id типа защитного слоя.</returns>
    public static ElementId GetOrCreateRebarCoverIdByDistance(Document doc, double dst)
    {
        FilteredElementCollector collector = new FilteredElementCollector(doc).OfClass(typeof(RebarCoverType));
        foreach (RebarCoverType cover in collector.Cast<RebarCoverType>())
        {
            if (System.Math.Round(cover.CoverDistance * 304.8) == dst) return cover.Id;
        }
        RebarCoverType newCover;
        using (Transaction tx = new(doc))
        {
            tx.Start("Создание нового типа защитного слоя");
            newCover = RebarCoverType.Create(doc, ((int)System.Math.Round(dst)).ToString(), dst / 304.8);
            tx.Commit();
        }
        return newCover.Id;
    }

    /// <summary>
    ///     Возвращает Id типов защитного слоя хоста по всем стандартным параметрам.
    ///     null на позиции означает, что параметр не задан или read-only.
    /// </summary>
    /// <param name="elem">Элемент-хост.</param>
    /// <returns>Список из 6 ElementId? (по числу BuiltInParameter защитного слоя).</returns>
    public static List<ElementId?> GetHostRebarCoverIds(Element elem)
    {
        List<ElementId?> coverIds = [];
        foreach (BuiltInParameter parameterName in ParameterNames)
        {
            Parameter coverParameter = elem.get_Parameter(parameterName);
            if (coverParameter != null && !coverParameter.IsReadOnly)
                coverIds.Add(coverParameter.AsElementId());
            else
                coverIds.Add(null);
        }
        return coverIds;
    }

    /// <summary>
    ///     Устанавливает хосту типы защитного слоя из списка Id.
    /// </summary>
    /// <param name="elem">Элемент-хост.</param>
    /// <param name="coverIds">Список Id типов защитного слоя (null = пропустить).</param>
    public static void SetRebarCoversToHost(Element elem, List<ElementId?> coverIds)
    {
        for (int i = 0; i < ParameterNames.Count; i++)
        {
            Parameter coverParameter = elem.get_Parameter(ParameterNames[i]);
            if (coverParameter != null && !coverParameter.IsReadOnly && coverIds[i] != null)
                coverParameter.Set(coverIds[i]);
        }
    }

    /// <summary>
    ///     Устанавливает хосту типы защитного слоя по расстояниям.
    /// </summary>
    /// <param name="elem">Элемент-хост.</param>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="dsts">Расстояния в футах (по числу стандартных параметров).</param>
    public static void SetRebarCoversToHost(Element elem, Document doc, List<double> dsts)
    {
        for (int i = 0; i < ParameterNames.Count; i++)
        {
            Parameter coverParameter = elem.get_Parameter(ParameterNames[i]);
            if (coverParameter != null && !coverParameter.IsReadOnly)
            {
                ElementId coverId = GetOrCreateRebarCoverIdByDistance(doc, dsts[i]);
                coverParameter.Set(coverId);
            }
        }
    }

    /// <summary>
    ///     Устанавливает хосту единое расстояние защитного слоя по всем параметрам.
    /// </summary>
    /// <param name="elem">Элемент-хост.</param>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="dst">Расстояние в футах.</param>
    public static void SetRebarCoversToHost(Element elem, Document doc, double dst)
    {
        for (int i = 0; i < ParameterNames.Count; i++)
        {
            Parameter coverParameter = elem.get_Parameter(ParameterNames[i]);
            if (coverParameter != null && !coverParameter.IsReadOnly)
            {
                ElementId coverId = GetOrCreateRebarCoverIdByDistance(doc, dst);
                coverParameter.Set(coverId);
            }
        }
    }

    /// <summary>
    ///     Обнуляет защитный слой арматуры у хоста (если хост валиден).
    /// </summary>
    /// <param name="elem">Элемент-хост.</param>
    public static void RebarCoversToZero(Element elem)
    {
        if (!RebarHostData.IsValidHost(elem)) return;
        Document doc = elem.Document;
        RebarHostData hostData = RebarHostData.GetRebarHostData(elem);
        ElementId coverId = GetOrCreateRebarCoverIdByDistance(doc, 0);
        if (doc.GetElement(coverId) is RebarCoverType rebarCoverType)
            hostData.SetCommonCoverType(rebarCoverType);
    }
}
