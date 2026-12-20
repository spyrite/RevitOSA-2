namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     DTO для данных перемычки. Заполняется сервисом LintelTools.
///     Не является моделью существующего элемента — это входные данные для создания перемычки.
///     Лист: зависит только от Revit API.
/// </summary>
public struct LintelData
{
    /// <summary>
    ///     Наименование для спецификации.
    /// </summary>
    public string ScheduleName { get; set; }

    /// <summary>
    ///     Название типа перемычки.
    /// </summary>
    public string TypeName { get; set; }

    /// <summary>
    ///     Тип семейства перемычки.
    /// </summary>
    public FamilySymbol? Type { get; set; }

    /// <summary>
    ///     Длина перемычки.
    /// </summary>
    public double L { get; set; }

    /// <summary>
    ///     Минимальная длина опирания.
    /// </summary>
    public double LsupportMin { get; set; }

    /// <summary>
    ///     Длина опирания слева.
    /// </summary>
    public double LsupportLeft { get; set; }

    /// <summary>
    ///     Длина опирания справа.
    /// </summary>
    public double LsupportRight { get; set; }

    /// <summary>
    ///     Высота перемычки.
    /// </summary>
    public double H { get; set; }

    /// <summary>
    ///     Толщина перемычки.
    /// </summary>
    public double T { get; set; }

    /// <summary>
    ///     Максимальная ширина проёма 1.
    /// </summary>
    public double MaxVoidWidth1 { get; set; }

    /// <summary>
    ///     Максимальная ширина проёма 2.
    /// </summary>
    public double MaxVoidWidth2 { get; set; }

    /// <summary>
    ///     Тип сечения перемычки.
    /// </summary>
    public CrossSectionType Section { get; set; }

    /// <summary>
    ///     Название материала.
    /// </summary>
    public string? MaterialName { get; set; }
}

/// <summary>
///     Тип сечения перемычки.
/// </summary>
public enum CrossSectionType
{
    /// <summary>
    ///     Брусовая перемычка.
    /// </summary>
    Bar,

    /// <summary>
    ///     Уголковая перемычка.
    /// </summary>
    Corner,

    /// <summary>
    ///     Уголковая зеркальная перемычка.
    /// </summary>
    CornerMirrored,

    /// <summary>
    ///     Арматурная перемычка.
    /// </summary>
    Rebar
}

/// <summary>
///     Тип примыкания перемычки.
/// </summary>
public enum LintelBoardering
{
    /// <summary>
    ///     Примыкание слева.
    /// </summary>
    Left,

    /// <summary>
    ///     Примыкание справа.
    /// </summary>
    Right,

    /// <summary>
    ///     Примыкание с обеих сторон.
    /// </summary>
    Both,

    /// <summary>
    ///     Нет примыкания.
    /// </summary>
    Nothing
}
