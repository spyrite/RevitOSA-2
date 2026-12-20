namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки спецификаций (шаблоны, маркировка).
/// </summary>
public class SchedulesSettings
{
    public int RebarScheduleTemplateIntId { get; set; } = -1;
    public int CIScheduleTemplateIntId { get; set; } = -1;
    public int MaterialScheduleTemplateIntId { get; set; } = -1;
    public int ContainerScheduleTemplateIntId { get; set; } = -1;
    public int ScheduleBorderLineStyleIntId { get; set; } = -1;
    public bool ScheduleAllowMarkingSimpleLineRebars { get; set; } = true;
    public int ScheduleMarkingMode { get; set; } = 1;
    public int ItemScheduleTemplateIntId { get; set; } = 0;
    public int ScheduleMarkingParameter { get; set; } = 0;
    public bool ScheduleMarkingPrefixAllowToSetValue { get; set; } = false;
    public string ScheduleMarkingPrefixDefaultValue { get; set; } = "";
    public string ScheduleMarkingPrefix { get; set; } = "";
    public bool ScheduleMarkingPrefixAllowDash { get; set; } = true;
}
