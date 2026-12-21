using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using System.Collections.Generic;
using System.Linq;
namespace RevitOSA.Assistants;

/// <summary>
///     Ассистент форса изменённой геометрии элементов (InstanceVoidCut).
///     Работает на SubTransaction. Нужен для корректного получения Solid
///     у FamilyInstance с вырезами (колонны, отверстия).
/// </summary>
public static class GeometryForcer
{
    /// <summary>
    ///     Имя временного семейства для форса геометрии.
    /// </summary>
    private const string TempFamilyName = "Семейство1";

    /// <summary>
    ///     Принудительно вычисляет изменённую геометрию элемента через InstanceVoidCut.
    ///     Создаёт временный FamilyInstance, пытается добавить вырез, откатывает SubTransaction.
    ///     После этого <c>elem.get_Geometry()</c> вернёт корректный Solid с учётом вырезов.
    /// </summary>
    /// <param name="doc">Документ Revit.</param>
    /// <param name="elemId">Id элемента для форса геометрии.</param>
    public static void GetModifiedGeometry(Document doc, ElementId elemId)
    {
        FamilySymbol? tempSymbol = new FilteredElementCollector(doc)
            .OfClass(typeof(FamilySymbol))
            .Cast<FamilySymbol>()
            .FirstOrDefault(sym => sym.FamilyName == TempFamilyName);

        Element? elem = doc.GetElement(elemId);
        if (tempSymbol is null || elem is not FamilyInstance fi || fi.Symbol.Family.IsInPlace || fi.HasModifiedGeometry())
            return;

        if (!tempSymbol.IsActive) tempSymbol.Activate();

        List<XYZ> insertPoints = GetBBoxVertices(elem);
        ElementId? tempId = null;

        using SubTransaction subTx = new(doc);
        foreach (XYZ point in insertPoints)
        {
            subTx.Start();
            Element tempElem = doc.Create.NewFamilyInstance(point, tempSymbol, StructuralType.NonStructural);
            try
            {
                InstanceVoidCutUtils.AddInstanceVoidCut(doc, fi, tempElem);
                tempId = tempElem.Id;
                subTx.Commit();
                break;
            }
            catch
            {
                subTx.RollBack();
                continue;
            }
        }

        if (tempId != null)
        {
            subTx.Start();
            doc.Delete(tempId);
            subTx.Commit();
        }
    }

    /// <summary>
    ///     Возвращает 8 вершин BoundingBox элемента (для поиска точки вставки временного семейства).
    /// </summary>
    /// <param name="elem">Элемент Revit.</param>
    /// <returns>Список из 8 вершин.</returns>
    private static List<XYZ> GetBBoxVertices(Element elem)
    {
        BoundingBoxXYZ? box = elem.get_BoundingBox(elem.Document.ActiveView);
        if (box is null) return [];

        XYZ min = box.Min;
        XYZ max = box.Max;
        return
        [
            min,
            new XYZ(max.X, min.Y, min.Z),
            new XYZ(min.X, max.Y, min.Z),
            new XYZ(min.X, min.Y, max.Z),
            max,
            new XYZ(min.X, max.Y, max.Z),
            new XYZ(max.X, min.Y, max.Z),
            new XYZ(max.X, max.Y, min.Z)
        ];
    }
}
