// ReSharper disable InconsistentNaming
namespace RevitOSA.Common.Parameters;

/// <summary>
///     Строковые имена проектных параметров (для поиска через Element.GetParameters).
///     Лист: зависит только от Revit API.
/// </summary>
public static class ParameterNames
{
    // Общие
    public const string pp_BClass = "1Пп_Класс бетона";
    public const string pp_Name = "1Пп_Наименование";
    public const string pp_SheetReference = "1Пп_Обозначение";
    public const string pp_StandartItem = "1Пп_Эталон";
    public const string pp_Number_OfCol = "1Пп_Номер столбца";
    public const string pp_Number_OfLevel = "1Пп_Номер этажа";

    // Контейнеры
    public const string pp_Container_Name = "1Пп_Наименование контейнера";
    public const string pp_Container_SheetReference = "1Пп_Обозначение контейнера";

    // Отделка
    public const string pp_Decor_Floor_Area = "1Пп_Отделка пола_Площадь";
    public const string pp_Decor_Floor_MinT = "1Пп_Отделка пола_Минимальная толщина";
    public const string pp_Decor_Ceiling_Area = "1Пп_Отделка потолка_Площадь";
    public const string pp_Decor_Wall_Area1 = "1Пп_Отделка стен_Площадь1";
    public const string pp_Decor_Wall_Area2 = "1Пп_Отделка стен_Площадь2";
    public const string pp_Decor_Wall_Area3 = "1Пп_Отделка стен_Площадь3";
    public const string pp_Decor_Wall_Area4 = "1Пп_Отделка стен_Площадь4";
    public const string pp_Decor_Wall_Area5 = "1Пп_Отделка стен_Площадь5";
    public const string pp_Decor_Wall_Description1 = "1Пп_Отделка стен_Описание1";
    public const string pp_Decor_Wall_Description2 = "1Пп_Отделка стен_Описание2";
    public const string pp_Decor_Wall_Description3 = "1Пп_Отделка стен_Описание3";
    public const string pp_Decor_Wall_Description4 = "1Пп_Отделка стен_Описание4";
    public const string pp_Decor_Wall_Description5 = "1Пп_Отделка стен_Описание5";
    public const string pp_Decor_Wall_MinT = "1Пп_Отделка стен_Минимальная толщина";

    // Арматура — стены
    public const string pp_Reinf_X_D = "1Пп_Арм_X_Диаметр";
    public const string pp_Reinf_X_Step = "1Пп_Арм_X_Шаг";
    public const string pp_Reinf_Y_D = "1Пп_Арм_Y_Диаметр";
    public const string pp_Reinf_Y_Step = "1Пп_Арм_Y_Шаг";
    public const string pp_Reinf_Cage_D = "1Пп_Арм_Каркас_Диаметр";
    public const string pp_Reinf_Edge_D = "1Пп_Арм_Торец_Диаметр";

    // Арматура — колонны / каркасы
    public const string pp_Reinf_X_N = "1Пп_Арм_X_Количество";
    public const string pp_Reinf_Y_N = "1Пп_Арм_Y_Количество";

    // Арматура — перекрытия / фундамент
    public const string pp_Reinf_XBottom_D = "1Пп_Арм_X_Низ_Диаметр";
    public const string pp_Reinf_XTop_D = "1Пп_Арм_X_Верх_Диаметр";
    public const string pp_Reinf_YBottom_D = "1Пп_Арм_Y_Низ_Диаметр";
    public const string pp_Reinf_YTop_D = "1Пп_Арм_Y_Верх_Диаметр";
    public const string pp_Reinf_MaxBottom_D = "1Пп_Арм_Max_Низ_Диаметр";
    public const string pp_Reinf_MaxTop_D = "1Пп_Арм_Max_Верх_Диаметр";
    public const string pp_Reinf_AddBottom_D = "1Пп_Арм_Доп_Низ_Диаметр";
    public const string pp_Reinf_AddTop_D = "1Пп_Арм_Доп_Верх_Диаметр";
    public const string pp_Reinf_AsCantilever = "1Пп_Арм_Консоль";
}
// ReSharper restore InconsistentNaming
