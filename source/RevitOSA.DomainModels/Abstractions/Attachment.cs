using System.Collections.Generic;
using Autodesk.Revit.DB;

namespace RevitOSA.DomainModels.Abstractions;

/// <summary>
///     Данные о примыкании (стена ↔ перегородка/бетон).
///     Лист: зависит только от Revit API.
/// </summary>
public struct Attachment
{
    public PlanarFace Face { get; set; }
    public double FaceH { get; set; }
    public Element? Concrete { get; set; }
    public object? PCache { get; set; }
    public XYZ Origin { get; set; }
    public List<XYZ>? LintelOrigins { get; set; }
}
