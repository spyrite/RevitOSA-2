using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Parameters;
using RevitOSA.Common.References;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Drawings;

/// <summary>
///     Модель листа Revit (только чтение).
///     Мутации (UpdateSheetName, UpdateOwnedViews, UpdateOwnedSchedules) вынесены в сервис.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class ViewSheetModel(Element elem) : ElementModelBase(elem)
{
    private Dimensions? _dims;
    private List<Viewport>? _viewports;
    private List<ViewportModel>? _viewportModels;
    private List<ScheduleSheetInstance>? _ssis;
    private List<string>? _elemMarks;

    /// <summary>
    ///     Лист Revit.
    /// </summary>
    public ViewSheet Sheet { get; } = elem is ViewSheet vs
        ? vs
        : throw new System.ArgumentException("Элемент не является листом", nameof(elem));

    /// <summary>
    ///     Имя листа.
    /// </summary>
    public string Name => Sheet.Name;

    /// <summary>
    ///     Номер листа (каскад: p_TitleBlock_SheetNumber → SheetNumber.Split('-').Last()).
    /// </summary>
    public string SheetNumber
    {
        get
        {
            Parameter? par = Sheet.get_Parameter(ParameterGuids.p_TitleBlock_SheetNumber);
            return par is { HasValue: true } ? par.AsString() : Sheet.SheetNumber.Split('-').Last();
        }
    }

    /// <summary>
    ///     Марка раздела проекта (общий параметр p_TitleBlock_SheetSet).
    /// </summary>
    public string? SheetSetMark => Sheet.get_Parameter(ParameterGuids.p_TitleBlock_SheetSet)?.AsString();

    /// <summary>
    ///     Размеры листа (ленивое вычисление).
    /// </summary>
    public Dimensions Dims => _dims ??= new Dimensions
    {
        W = Sheet.Outline.Max.U - Sheet.Outline.Min.U,
        H = Sheet.Outline.Max.V - Sheet.Outline.Min.V
    };

    /// <summary>
    ///     Видовые экраны листа (ленивое вычисление).
    /// </summary>
    public List<Viewport> Viewports => _viewports ??= [.. Sheet.GetAllViewports()
        .Select(id => Doc.GetElement(id) as Viewport)
        .Where(vp => vp != null)
        .Cast<Viewport>()];

    /// <summary>
    ///     Модели видовых экранов листа (ленивое вычисление).
    /// </summary>
    public List<ViewportModel> ViewportModels => _viewportModels ??= [.. Viewports.Select(vp => new ViewportModel(vp))];

    /// <summary>
    ///     Экземпляры спецификаций на листе (ленивое вычисление).
    /// </summary>
    public List<ScheduleSheetInstance> SSIs
    {
        get
        {
            return _ssis ??= [.. Sheet.GetDependentElements(
        new ElementClassFilter(typeof(ScheduleSheetInstance)))
        .Select(id => Doc.GetElement(id) as ScheduleSheetInstance)
        .Where(ssi => ssi != null && !ssi.IsTitleblockRevisionSchedule)
        .Cast<ScheduleSheetInstance>()];
        }
    }

    /// <summary>
    ///     Модели спецификаций на листе (ленивое вычисление, уникальные по Schedule.Id).
    /// </summary>
    public List<ScheduleModel> ScheduleModels => field ??= [.. SSIs
        .Select(ssi => Doc.GetElement(ssi.ScheduleId) as ViewSchedule)
        .Where(vs => vs != null)
        .Cast<ViewSchedule>()
        .DistinctBy(vs => vs.Id)
        .Select(vs => new ScheduleModel(vs))];

    /// <summary>
    ///     Марки элементов на видовых экранах листа (уникальные).
    /// </summary>
    public List<string> ElemMarks => _elemMarks ??= [.. ViewportModels
        .Select(vm => vm.View?.Name)
        .Where(name => name != null)
        .Cast<string>()
        .Select(name => GetElemMarkFromViewName(name))
        .Where(mark => mark != null)
        .Cast<string>()
        .Distinct()];

    /// <summary>
    ///     Строка марок элементов, разделённых запятыми.
    /// </summary>
    public string ElemMarksString => string.Join(", ", ElemMarks);

    /// <summary>
    ///     Сборка листа (если есть).
    /// </summary>
    public AssemblyInstance? AI => Doc.GetElement(Sheet.GetDependentElements(
        new ElementClassFilter(typeof(AssemblyInstance))).FirstOrDefault()) as AssemblyInstance;

    /// <summary>
    ///     Возвращает марку элемента из имени вида (lookup по ElemMarkDescriptions).
    /// </summary>
    /// <param name="viewName">Имя вида.</param>
    /// <returns>Марка элемента или null.</returns>
    private static string? GetElemMarkFromViewName(string viewName)
    {
        foreach (string namePart in viewName.Split(['_', ' ', ','], System.StringSplitOptions.RemoveEmptyEntries))
        {
            string prefix = namePart.Split('-').First();
            if (ElemMarkDescriptions.GetDescription(prefix) != null)
                return namePart;
        }
        return null;
    }

    /// <summary>
    ///     Размеры листа.
    /// </summary>
    public struct Dimensions
    {
        /// <summary>
        ///     Ширина листа.
        /// </summary>
        public double W { get; set; }

        /// <summary>
        ///     Высота листа.
        /// </summary>
        public double H { get; set; }
    }
}
