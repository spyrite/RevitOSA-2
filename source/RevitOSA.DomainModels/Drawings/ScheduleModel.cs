using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitOSA.Common.Tools;
using RevitOSA.DomainModels.Abstractions;

namespace RevitOSA.DomainModels.Drawings;

/// <summary>
///     Модель спецификации Revit (только чтение).
///     Содержит параметры спецификации, поля, фильтры и данные сортировки/группировки.
///     Мутации (GetCalculatedValuesDicts с SubTransaction) вынесены в сервис.
///     Лист: зависит только от Revit API и Common.
/// </summary>
public class ScheduleModel(Element elem) : ElementModelBase(elem)
{
    private FieldLists? _fields;
    private List<FilterData>? _filtersData;
    private List<SortGroupFieldData>? _sgfsData;

    /// <summary>
    ///     Спецификация Revit.
    /// </summary>
    public ViewSchedule Schedule { get; } = elem is ViewSchedule vs
        ? vs
        : throw new System.ArgumentException("Элемент не является спецификацией", nameof(elem));

    /// <summary>
    ///     Имя спецификации.
    /// </summary>
    public string Name => Schedule.Name;

    /// <summary>
    ///     Флаг отображения заголовка спецификации.
    /// </summary>
    public bool WithTitle => Schedule.Definition.ShowTitle;

    /// <summary>
    ///     Поля спецификации (ленивое вычисление).
    /// </summary>
    public FieldLists Fields => _fields ??= GetFieldLists();

    /// <summary>
    ///     Данные фильтров спецификации (ленивое вычисление).
    /// </summary>
    public List<FilterData> FiltersData => _filtersData ??= GetFiltersData();

    /// <summary>
    ///     Данные сортировки/группировки спецификации (ленивое вычисление).
    /// </summary>
    public List<SortGroupFieldData> SGFsData => _sgfsData ??= GetSGFsData();

    /// <summary>
    ///     Возвращает список полей спецификации (все, количества, видимые).
    /// </summary>
    /// <returns>Структура FieldLists.</returns>
    private FieldLists GetFieldLists()
    {
        return new FieldLists
        {
            All = [.. Schedule.Definition.GetFieldOrder().Select(id => Schedule.Definition.GetField(id))],
            Quantity = [.. Schedule.Definition.GetFieldOrder()
                .Select(id => Schedule.Definition.GetField(id))
                .Where(f => f.GetName().StartsWith("Количество"))],
            Visible = [.. Schedule.Definition.GetFieldOrder()
                .Select(id => Schedule.Definition.GetField(id))
                .Where(f => !f.IsHidden)]
        };
    }

    /// <summary>
    ///     Возвращает список данных фильтров спецификации.
    /// </summary>
    /// <returns>Список FilterData.</returns>
    private List<FilterData> GetFiltersData()
    {
        List<FilterData> filtersData = [];
        foreach (ScheduleFilter filter in Schedule.Definition.GetFilters())
        {
            ScheduleField field = Schedule.Definition.GetField(filter.FieldId);
            FilterData filterData = new()
            {
                Filter = filter,
                Field = field,
                FilterType = filter.FilterType
            };
            if (field.HasSchedulableField)
            {
                filterData.ParId = field.GetSchedulableField().ParameterId;
                filterData.Value = GetFilterValue(filter);
            }
            filtersData.Add(filterData);
        }
        return filtersData;
    }

    /// <summary>
    ///     Возвращает список данных сортировки/группировки спецификации.
    /// </summary>
    /// <returns>Список SortGroupFieldData.</returns>
    private List<SortGroupFieldData> GetSGFsData()
    {
        List<SortGroupFieldData> sgfsData = [];
        foreach (ScheduleSortGroupField sgf in Schedule.Definition.GetSortGroupFields())
        {
            ScheduleField field = Schedule.Definition.GetField(sgf.FieldId);
            sgfsData.Add(new SortGroupFieldData
            {
                SGF = sgf,
                Field = field,
                Name = field.GetName(),
                IsCalculated = field.IsCalculatedField,
                Order = sgf.SortOrder
            });
        }
        return sgfsData;
    }

    /// <summary>
    ///     Возвращает значение фильтра по его типу.
    /// </summary>
    /// <param name="filter">Фильтр спецификации.</param>
    /// <returns>Значение фильтра или null.</returns>
    private static object? GetFilterValue(ScheduleFilter filter)
    {
        if (filter.IsDoubleValue) return filter.GetDoubleValue();
        if (filter.IsElementIdValue) return filter.GetElementIdValue();
        if (filter.IsIntegerValue) return filter.GetIntegerValue();
        if (filter.IsStringValue) return filter.GetStringValue();
        return null;
    }

    /// <summary>
    ///     Списки полей спецификации.
    /// </summary>
    public struct FieldLists
    {
        /// <summary>
        ///     Все поля спецификации.
        /// </summary>
        public List<ScheduleField> All { get; set; }

        /// <summary>
        ///     Поля с именем, начинающимся на "Количество".
        /// </summary>
        public List<ScheduleField> Quantity { get; set; }

        /// <summary>
        ///     Видимые поля спецификации.
        /// </summary>
        public List<ScheduleField> Visible { get; set; }
    }

    /// <summary>
    ///     Данные фильтра спецификации.
    /// </summary>
    public struct FilterData
    {
        /// <summary>
        ///     Фильтр спецификации.
        /// </summary>
        public ScheduleFilter Filter { get; set; }

        /// <summary>
        ///     Поле спецификации.
        /// </summary>
        public ScheduleField Field { get; set; }

        /// <summary>
        ///     Тип фильтра.
        /// </summary>
        public ScheduleFilterType FilterType { get; set; }

        /// <summary>
        ///     Id параметра фильтра.
        /// </summary>
        public ElementId ParId { get; set; }

        /// <summary>
        ///     Значение фильтра.
        /// </summary>
        public object? Value { get; set; }
    }

    /// <summary>
    ///     Данные поля сортировки/группировки спецификации.
    /// </summary>
    public struct SortGroupFieldData
    {
        /// <summary>
        ///     Поле сортировки/группировки.
        /// </summary>
        public ScheduleSortGroupField SGF { get; set; }

        /// <summary>
        ///     Поле спецификации.
        /// </summary>
        public ScheduleField Field { get; set; }

        /// <summary>
        ///     Имя поля.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///     Флаг вычисляемого поля.
        /// </summary>
        public bool IsCalculated { get; set; }

        /// <summary>
        ///     Порядок сортировки.
        /// </summary>
        public ScheduleSortOrder Order { get; set; }
    }
}
