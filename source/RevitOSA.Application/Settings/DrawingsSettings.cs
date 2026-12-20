namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки чертежей (виды, листы, нумерация).
/// </summary>
public class DrawingsSettings
{
    public double HorizViewSectionOffsetSide { get; set; } = 500;
    public double HorizViewSectionOffsetBot { get; set; } = 600;
    public double HorizViewSectionOffsetTop { get; set; } = 600;
    public double HorizViewSectionOffsetFront1 { get; set; } = 250;
    public double HorizViewSectionOffsetRear { get; set; } = 250;
    public double VertViewSectionOffsetSide { get; set; } = 500;
    public double VertViewSectionOffsetTop { get; set; } = 1600;
    public double VertViewSectionOffsetBot { get; set; } = 400;
    public double VertViewSectionOffsetFront { get; set; } = 170;
    public double VertViewSectionOffsetRear { get; set; } = 170;
    public int HorizViewSectionTemplateIntId { get; set; } = -1;
    public int VertViewSectionTemplateIntId { get; set; } = -1;
    public int HorizViewSectionTypeIntId { get; set; } = -1;
    public int VertViewSectionTypeIntId { get; set; } = -1;
    public bool VertViewSectionAllowAdjustGrids { get; set; } = true;
    public bool VertViewSectionAllowCreateCITags { get; set; } = true;
    public bool VertViewSectionAllowAdjustRebarPresentation { get; set; } = true;
    public bool VertViewSectionAllowCreateViewBorders { get; set; } = true;
    public bool HorizViewSectionAllowAdjustGrids { get; set; } = true;
    public bool HorizViewSectionAllowCreateCITags { get; set; } = true;
    public bool HorizViewSectionAllowCreateViewBorders { get; set; } = true;
    public bool HorizViewSectionAllowReplaceGridBubblesByAnnotations { get; set; } = true;
    public bool HorizViewSectionAllowCreation1 { get; set; } = false;
    public bool HorizViewSectionAllowCreation2 { get; set; } = false;
    public bool HorizViewSectionAllowCreation3 { get; set; } = false;
    public bool VertViewSectionAllowCreation { get; set; } = false;
    public double HorizViewSectionOffsetFront2 { get; set; } = 500;
    public double HorizViewSectionOffsetFront3 { get; set; } = 750;
    public int UserTitleBlockTypeIntId { get; set; } = -1;
    public string SheetSetCurrentMark { get; set; } = "КЖ0";
    public bool SheetNumerationPrefixEqualsSheetSet { get; set; } = true;
}
