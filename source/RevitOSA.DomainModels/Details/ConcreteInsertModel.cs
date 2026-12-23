using Autodesk.Revit.DB;
using RevitOSA.Common.Extensions;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Details;

/// <summary>
///     Модель закладной детали Revit (FamilyInstance с категорией GenericModel/StructConnections).
///     Содержит параметры закладной детали и геометрию (только чтение).
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class ConcreteInsertModel(Element elem) : ElementModelBase(elem)
{
    private ConcreteInsertGeometry? _geometry;

    private FamilySymbol? _elemType;

    /// <summary>
    ///     Закладная деталь Revit (FamilyInstance).
    /// </summary>
    public FamilyInstance Insert { get; } = elem is FamilyInstance fi
        ? fi
        : throw new System.ArgumentException("Элемент не является закладной деталью", nameof(elem));

    /// <summary>
    ///     Геометрия закладной детали.
    /// </summary>
    public ConcreteInsertGeometry Geometry => _geometry ??= new ConcreteInsertGeometry(Insert);

    /// <summary>
    ///     Тип закладной детали (FamilySymbol).
    /// </summary>
    public FamilySymbol ElemType => _elemType ??= Insert.Symbol;

    /// <summary>
    ///     Имя семейства закладной детали.
    /// </summary>
    public string FamilyName => ElemType.FamilyName;

    /// <summary>
    ///     Марка закладной детали.
    /// </summary>
    public string? Mark => Insert.GetElementMark();

    /// <summary>
    ///     Флаг, является ли элемент закладной деталью (имя семейства начинается на "220_" или "261_Монтажная петля").
    /// </summary>
    public bool IsConcreteInsert => FamilyName.StartsWith("220_") || FamilyName.StartsWith("261_Монтажная петля");

    /// <summary>
    ///     Id сборки, если закладная деталь входит в сборку.
    /// </summary>
    public ElementId? GroupId => Insert.GroupId != ElementId.InvalidElementId ? Insert.GroupId : null;

    /// <summary>
    ///     Начало группы, если закладная деталь входит в группу.
    /// </summary>
    public XYZ? GroupOrigin
    {
        get
        {
            if (GroupId == null) return null;
            if (Doc.GetElement(GroupId) is not Group group) return null;
            return (group.Location as LocationPoint)?.Point;
        }
    }
}
