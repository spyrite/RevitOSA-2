using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Details;

/// <summary>
///     Геометрия закладной детали (FamilyInstance с категорией GenericModel/StructConnections).
///     Лист: зависит только от Revit API.
/// </summary>
public class ConcreteInsertGeometry(FamilyInstance insert) : FamilyInstanceGeometry(insert)
{
    /// <summary>
    ///     Закладная деталь Revit.
    /// </summary>
    public FamilyInstance Insert { get; } = insert;

    /// <summary>
    ///     Вычисляет Solid и группирует грани по сторонам.
    /// </summary>
    public override void GetSolidData()
    {
        base.GetSolidData();
        GetExtendedFacesData();
    }

    /// <summary>
    ///     Вычисляет Solid в целевом документе и группирует грани по сторонам.
    /// </summary>
    /// <param name="targetDoc">Целевой документ.</param>
    public override void GetSolidData(Document targetDoc)
    {
        base.GetSolidData(targetDoc);
        GetExtendedFacesData();
    }
}
