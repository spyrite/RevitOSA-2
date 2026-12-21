using System;
using Autodesk.Revit.DB;
namespace RevitOSA.Common.Extensions;

/// <summary>
///     Extension-методы для XYZ.
///     Заменяют старые статические методы из GeometryTools.
///     Лист: зависит только от Revit API.
/// </summary>
public static class XYZExtensions
{
    /// <summary>
    ///     Возвращает вектор с абсолютными компонентами (|x|,|y|,|z|).
    /// </summary>
    /// <param name="vec">Вектор.</param>
    /// <returns>Вектор из абсолютных компонент.</returns>
    public static XYZ AbsXYZ(this XYZ vec) => new(Math.Abs(vec.X), Math.Abs(vec.Y), Math.Abs(vec.Z));

    /// <summary>
    ///     Проецирует точку на плоскость.
    /// </summary>
    /// <param name="point">Точка.</param>
    /// <param name="plane">Плоскость.</param>
    /// <returns>Спроецированная точка.</returns>
    public static XYZ ProjectOntoPlane(this XYZ point, Plane plane)
    {
        plane.Project(point, out UV uv, out _);
        return plane.Origin + plane.XVec * uv.U + plane.YVec * uv.V;
    }
}
