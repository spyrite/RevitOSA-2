using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Чистые геометрические хелперы: только Revit API, без транзакций и без моделей.
///     Лист: зависит только от Revit API.
/// </summary>
public static class GeometryTools
{
    /// <summary>
    ///     Создаёт Solid по BoundingBox с указанным началом.
    /// </summary>
    /// <param name="box">BoundingBox.</param>
    /// <param name="origin">Начальная точка (нижний-левый-передний угол).</param>
    /// <returns>Полученный Solid.</returns>
    public static Solid CreateSolidFromBBox(BoundingBoxXYZ box, XYZ origin)
    {
        XYZ minPoint = box.Transform.OfPoint(box.Min);
        XYZ maxPoint = box.Transform.OfPoint(box.Max);
        XYZ diagonal = maxPoint - minPoint;
        double diagonalL = minPoint.DistanceTo(maxPoint);
        Transform transform = box.Transform;
        List<XYZ> dirs = [transform.BasisX, transform.BasisY, transform.BasisZ];
        List<double> dims = [];
        for (int i = 0; i < dirs.Count; i++) dims.Add(diagonalL * Math.Cos(diagonal.AngleTo(dirs[i])));
        XYZ p1 = origin + dirs[0] * dims[0];
        XYZ p2 = p1 + dirs[1] * dims[1];
        XYZ p3 = p2 - dirs[0] * dims[0];
        List<XYZ> points = [origin, p1, p2, p3];
        List<Curve> lines =
        [
            Line.CreateBound(points[3], points[0]),
            Line.CreateBound(points[0], points[1]),
            Line.CreateBound(points[1], points[2]),
            Line.CreateBound(points[2], points[3])
        ];
        List<CurveLoop> cls = [CurveLoop.Create(lines)];
        return GeometryCreationUtilities.CreateExtrusionGeometry(cls, dirs[2], dims[2]);
    }

    /// <summary>
    ///     Возвращает Solid элемента через get_Geometry (без форса изменённой геометрии).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="cloneSolid">Клонировать ли Solid (для безопасной модификации).</param>
    /// <returns>Solid с ненулевым объёмом или null.</returns>
    public static Solid? GetSolid(Element elem, bool cloneSolid)
    {
        Options opt = new();
        if (!cloneSolid) opt.ComputeReferences = true;
        List<GeometryObject> geometry = [.. elem.get_Geometry(opt)];
        Solid? solid = null;

        if (elem is FamilyInstance fi)
        {
            List<GeometryObject> geomInst = geometry.FirstOrDefault(g => g is GeometryInstance) is GeometryInstance gi
                ? [.. gi.GetInstanceGeometry()]
                : [];
            if (fi.Symbol.Family.IsInPlace)
                solid = geomInst.OfType<Solid>().FirstOrDefault(s => s.Volume > 0);
            else if (fi.HasModifiedGeometry())
                solid = geometry.OfType<Solid>().FirstOrDefault(s => s.Volume > 0);
            else
                solid = geomInst.OfType<Solid>().FirstOrDefault(s => s.Volume > 0);
        }

        solid ??= geometry.OfType<Solid>().FirstOrDefault(s => s.Volume > 0);
        if (cloneSolid && solid != null) solid = SolidUtils.Clone(solid);
        return solid;
    }

    /// <summary>
    ///     Возвращает Solid элемента, трансформированный в целевой документ по разнице SharedPosition базовых точек.
    /// </summary>
    /// <param name="elem">Элемент-источник.</param>
    /// <param name="targetDoc">Целевой документ.</param>
    /// <returns>Трансформированный Solid или null.</returns>
    public static Solid? GetSolidInTargetDoc(Element elem, Document targetDoc)
    {
        Solid? solid = GetSolid(elem, false);
        if (solid == null) return null;
        BasePoint sourceBp = BasePoint.GetProjectBasePoint(elem.Document);
        BasePoint targetBp = BasePoint.GetProjectBasePoint(targetDoc);
        Transform transform = Transform.CreateTranslation(sourceBp.SharedPosition - targetBp.SharedPosition);
        return SolidUtils.CreateTransformed(solid, transform);
    }

    /// <summary>
    ///     Трансформирует готовый Solid из исходного документа в целевой по разнице SharedPosition базовых точек.
    /// </summary>
    /// <param name="solid">Исходный Solid.</param>
    /// <param name="sourceDoc">Документ-источник.</param>
    /// <param name="targetDoc">Документ-цель.</param>
    /// <returns>Трансформированный Solid.</returns>
    public static Solid GetSolidInTargetDoc(Solid solid, Document sourceDoc, Document targetDoc)
    {
        BasePoint sourceBp = BasePoint.GetProjectBasePoint(sourceDoc);
        BasePoint targetBp = BasePoint.GetProjectBasePoint(targetDoc);
        Transform transform = Transform.CreateTranslation(sourceBp.SharedPosition - targetBp.SharedPosition);
        return SolidUtils.CreateTransformed(solid, transform);
    }

    /// <summary>
    ///     Склеивает Solid из всех субкомпонентов сложного семейства.
    /// </summary>
    /// <param name="fi">Экземпляр семейства.</param>
    /// <returns>Объединённый Solid или null.</returns>
    public static Solid? GetClonedSolidForComplicateFI(FamilyInstance fi)
    {
        Document doc = fi.Document;
        Solid? solid = null;
        Options opt = new();
        foreach (ElementId subId in fi.GetSubComponentIds())
        {
            if (doc.GetElement(subId) is not FamilyInstance subFI) continue;
            List<GeometryObject> geometry = [.. subFI.get_Geometry(opt)];
            List<GeometryObject> geomInst = geometry.FirstOrDefault(g => g is GeometryInstance) is GeometryInstance gi
                ? [.. gi.GetInstanceGeometry()]
                : [];
            List<Solid> subSolids = [.. geomInst.OfType<Solid>().Where(s => s.Volume > 0)];
            if (subSolids.Count == 0) continue;
            if (solid == null) solid = SolidUtils.Clone(subSolids.First());
            foreach (Solid subSolid in subSolids)
                BooleanOperationsUtils.ExecuteBooleanOperationModifyingOriginalSolid(solid, subSolid, BooleanOperationsType.Union);
        }
        return solid;
    }

    /// <summary>
    ///     Возвращает высоту Solid по разнице Z плоских граней.
    /// </summary>
    /// <param name="solid">Solid.</param>
    /// <returns>Высота.</returns>
    public static double GetSolidHeight(Solid solid)
    {
        List<double> zs = [.. solid.Faces.OfType<PlanarFace>().Select(f => f.Origin.Z)];
        return zs.Max() - zs.Min();
    }

    /// <summary>
    ///     Возвращает Solid, расширенный по контуру нижней грани на scale мм.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <param name="scale">Отступ в мм.</param>
    /// <returns>Расширенный Solid или null.</returns>
    public static Solid? GetScaledSolid(Element elem, double scale)
    {
        Solid? sourceSolid = GetSolid(elem, false);
        if (sourceSolid == null) return null;
        double h = GetSolidHeight(sourceSolid);
        Solid? scaledSolid = null;
        foreach (PlanarFace face in sourceSolid.Faces)
        {
            if (!face.FaceNormal.Normalize().IsAlmostEqualTo(-XYZ.BasisZ)) continue;
            List<CurveLoop> cls = [.. face.GetEdgesAsCurveLoops()];
            List<CurveLoop> newCls = [.. cls.Select(cl => CurveLoop.CreateViaOffset(cl, scale / 304.8, -XYZ.BasisZ))];
            Solid newSolid = GeometryCreationUtilities.CreateExtrusionGeometry(newCls, XYZ.BasisZ, h);
            if (scaledSolid == null) { scaledSolid = newSolid; continue; }
            BooleanOperationsUtils.ExecuteBooleanOperationModifyingOriginalSolid(scaledSolid, newSolid, BooleanOperationsType.Union);
        }
        return scaledSolid;
    }

    /// <summary>
    ///     Расширяет контур грани на dstX/dstY по локальным осям и выдавливает Solid.
    /// </summary>
    /// <param name="face">Плоская грань.</param>
    /// <param name="dstX">Отступ по X грани.</param>
    /// <param name="dstY">Отступ по Y грани.</param>
    /// <param name="extrudeDst">Длина выдавливания.</param>
    /// <param name="inversed">Выдавливать в обратную сторону нормали.</param>
    /// <returns>Полученный Solid или null при ошибке.</returns>
    public static Solid? GetExtendedSolidFromFace(PlanarFace face, double dstX, double dstY, double extrudeDst, bool inversed)
    {
        XYZ xDir = face.XVector;
        XYZ yDir = face.YVector;
        List<CurveLoop> cls = [.. face.GetEdgesAsCurveLoops()];
        List<CurveLoop> newCls = [];
        foreach (CurveLoop cl in cls)
        {
            XYZ clNormal = cl.GetPlane().Normal;
            List<double> offsetDsts = [];
            foreach (Curve curve in cl)
            {
                if (curve is Line line)
                {
                    XYZ lineYDir = line.Direction.CrossProduct(clNormal);
                    if (lineYDir.IsAlmostEqualTo(xDir) || lineYDir.IsAlmostEqualTo(-xDir)) offsetDsts.Add(dstX);
                    else if (lineYDir.IsAlmostEqualTo(yDir) || lineYDir.IsAlmostEqualTo(-yDir)) offsetDsts.Add(dstY);
                    else offsetDsts.Add(0);
                }
                else offsetDsts.Add(0);
            }
            newCls.Add(CurveLoop.CreateViaOffset(cl, offsetDsts, clNormal));
        }
        XYZ extrudeDir = inversed ? -face.FaceNormal : face.FaceNormal;
        try { return GeometryCreationUtilities.CreateExtrusionGeometry(newCls, extrudeDir, extrudeDst); }
        catch { return null; }
    }

    /// <summary>
    ///     Модуль вектора покомпонентно (|x|,|y|,|z|).
    /// </summary>
    /// <param name="vec">Вектор.</param>
    /// <returns>Вектор из абсолютных компонент.</returns>
    public static XYZ VecABS(XYZ vec) => new(Math.Abs(vec.X), Math.Abs(vec.Y), Math.Abs(vec.Z));

    /// <summary>
    ///     Возвращает 8 вершин BoundingBox элемента.
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>Список вершин.</returns>
    public static List<XYZ> GetBBoxVertices(Element elem)
    {
        Document doc = elem.Document;
        BoundingBoxXYZ box = elem.get_BoundingBox(doc.ActiveView);
        XYZ diagonal = box.Max - box.Min;
        double diagonalL = box.Min.DistanceTo(box.Max);
        double l = diagonalL * Math.Cos(diagonal.AngleTo(XYZ.BasisX));
        double b = diagonalL * Math.Cos(diagonal.AngleTo(XYZ.BasisY));
        double h = diagonalL * Math.Cos(diagonal.AngleTo(XYZ.BasisZ));
        return
        [
            box.Min, box.Min + XYZ.BasisX * l, box.Min + XYZ.BasisY * b, box.Min + XYZ.BasisZ * h,
            box.Max, box.Max - XYZ.BasisX * l, box.Max - XYZ.BasisY * b, box.Max - XYZ.BasisZ * h
        ];
    }

    /// <summary>
    ///     Возвращает вектор «нормали/толщины» элемента (Orientation стены, BasisY FI, нормаль плиты).
    /// </summary>
    /// <param name="elem">Элемент.</param>
    /// <returns>Направление.</returns>
    public static XYZ GetElementOrientation(Element elem) => elem switch
    {
        FamilyInstance fi => fi.GetTransform().BasisY,
        Wall wall => wall.Orientation,
        Floor floor => Transform.CreateRotation(XYZ.BasisZ, floor.SpanDirectionAngle).OfVector(XYZ.BasisY),
        _ => XYZ.BasisY
    };

    /// <summary>
    ///     Максимальное расстояние между точками набора.
    /// </summary>
    /// <param name="points">Точки.</param>
    /// <returns>Наибольшая дистанция.</returns>
    public static double GetPointArrayLength(List<XYZ> points)
    {
        List<double> dsts = [];
        foreach (XYZ p0 in points) foreach (XYZ p1 in points) dsts.Add(p0.DistanceTo(p1));
        return dsts.Max();
    }

    /// <summary>
    ///     Упорядоченные по углу вокруг центра вершины контура из набора линий.
    /// </summary>
    /// <param name="lines">Линии контура.</param>
    /// <returns>Упорядоченные точки или null (если линий меньше двух).</returns>
    public static List<XYZ>? GetOrderedVerticesFromLineSet(List<Line> lines)
    {
        if (lines.Count <= 1) return null;
        List<XYZ> points = [.. lines.Select(l => l.GetEndPoint(0))];
        foreach (Line line in lines)
        {
            XYZ p1 = line.GetEndPoint(1);
            if (!points.Any(p => p.IsAlmostEqualTo(p1))) points.Add(p1);
        }
        XYZ center = new(points.Sum(p => p.X) / points.Count, points.Sum(p => p.Y) / points.Count, points.Sum(p => p.Z) / points.Count);
        Plane workPlane = Plane.CreateByThreePoints(points[0], points[1], points[2]);
        return [.. points.OrderBy(p => workPlane.XVec.AngleOnPlaneTo(p - center, workPlane.Normal))];
    }

    /// <summary>
    ///     Проекция точки на плоскость.
    /// </summary>
    /// <param name="plane">Плоскость.</param>
    /// <param name="point">Точка.</param>
    /// <returns>Спроецированная точка.</returns>
    public static XYZ ProjectPointOntoPlane(Plane plane, XYZ point)
    {
        plane.Project(point, out UV uv, out _);
        return plane.Origin + plane.XVec * uv.U + plane.YVec * uv.V;
    }

    /// <summary>
    ///     Переводит точку из координат связанной модели в текущую (по трансформации линка и базовым точкам).
    /// </summary>
    /// <param name="currentDoc">Текущий документ.</param>
    /// <param name="link">Экземпляр связанной модели.</param>
    /// <param name="sourcePoint">Точка в связанной модели.</param>
    /// <returns>Точка в текущем документе.</returns>
    public static XYZ ConvertPointToCurrentDocCoordinateSystem(Document currentDoc, RevitLinkInstance link, XYZ sourcePoint)
    {
        XYZ currentDocBasePoint = BasePoint.GetProjectBasePoint(currentDoc).Position;
        XYZ linkDocBasePoint = BasePoint.GetProjectBasePoint(link.GetLinkDocument()).Position;
        XYZ linkLocationPoint = link.GetTransform().Origin;
        return sourcePoint + ((linkDocBasePoint + linkLocationPoint) + currentDocBasePoint);
    }

    /// <summary>
    ///     Сводный угол по двум осям (бета = atan2, альфа-сумма = alphaX/cos(beta)).
    /// </summary>
    /// <param name="alphaX">Угол по X.</param>
    /// <param name="alphaY">Угол по Y.</param>
    /// <returns>Список {alphaSum, betta}.</returns>
    public static List<double> SummaryXYAngleData(double alphaX, double alphaY)
    {
        double betta = Math.Atan2(alphaY, alphaX);
        double alphaSum = alphaX / Math.Cos(betta);
        return [alphaSum, betta];
    }
}
