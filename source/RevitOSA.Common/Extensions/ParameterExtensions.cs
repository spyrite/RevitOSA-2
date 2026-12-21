using Autodesk.Revit.DB;
namespace RevitOSA.Common.Extensions;

/// <summary>
///     Extension-методы для Parameter.
///     Заменяют старые статические методы из ElementParametersReader.
///     Лист: зависит только от Revit API.
/// </summary>
public static class ParameterExtensions
{
    /// <summary>
    ///     Возвращает значение параметра как object (длины округляются до мм).
    /// </summary>
    /// <param name="par">Параметр.</param>
    /// <param name="sourceElem">Элемент-источник (для ElementId-значений).</param>
    /// <returns>Значение или null.</returns>
    public static object? GetValue(this Parameter par, Element sourceElem)
    {
        return par.StorageType switch
        {
            StorageType.Integer => par.AsInteger(),
            StorageType.Double => Math.Round(par.AsDouble() * (par.Definition.GetDataType() == SpecTypeId.Length ? 304.8 : 1)),
            StorageType.String => par.AsString(),
            StorageType.ElementId => sourceElem.Document.GetElement(par.AsElementId()) is ImageType it
                ? it.Name
                : par.AsElementId(),
            _ => null
        };
    }
}
