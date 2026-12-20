using Autodesk.Revit.DB;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Drawings;

/// <summary>
///     Модель видового экрана Revit (только чтение).
///     Лист: зависит только от Revit API.
/// </summary>
public class ViewportModel(Element elem) : ElementModelBase(elem)
{
    /// <summary>
    ///     Видовой экран Revit.
    /// </summary>
    public Viewport Viewport { get; } = elem is Viewport vp
        ? vp
        : throw new System.ArgumentException("Элемент не является видовым экраном", nameof(elem));

    /// <summary>
    ///     Id вида, отображаемого в видовом экране.
    /// </summary>
    public ElementId ViewId => Viewport.ViewId;

    /// <summary>
    ///     Outline видового экрана на листе.
    /// </summary>
    public Outline BoxOutline => Viewport.GetBoxOutline();

    /// <summary>
    ///     Вид, отображаемый в видовом экране (ленивое вычисление).
    /// </summary>
    public View? View => Doc.GetElement(ViewId) as View;

    /// <summary>
    ///     Центр видового экрана (середина диагонали Outline).
    /// </summary>
    public XYZ Center
    {
        get
        {
            Outline outline = BoxOutline;
            return Line.CreateBound(
                new XYZ(outline.MinimumPoint.X, outline.MinimumPoint.Y, 0),
                new XYZ(outline.MaximumPoint.X, outline.MaximumPoint.Y, 0)
            ).Evaluate(0.5, true);
        }
    }
}
