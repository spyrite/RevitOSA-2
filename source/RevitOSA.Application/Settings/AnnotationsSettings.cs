namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки аннотаций (отступы, типы линий, маскировка).
/// </summary>
public class AnnotationsSettings
{
    public double GridTailL0 { get; set; } = 100;
    public double CITagOffsetA0 { get; set; } = 400;
    public double CITagOffsetA1 { get; set; } = 220;
    public double CITagOffsetA2 { get; set; } = 200;
    public int RebarBoundLineStyleIntId { get; set; } = -1;
    public int RebarHiddenPatternIntId { get; set; } = -1;
    public int CropLineTypeIntId { get; set; } = -1;
    public int CITagTypeIntId { get; set; } = -1;
    public int GridAnnBubbleTypeIntId { get; set; } = -1;
    public int RebarTagTypeSingleIntId { get; set; } = -1;
    public int RebarTagTypeArrows1IntId { get; set; } = -1;
    public int RebarTagTypeArrows2IntId { get; set; } = -1;
    public bool CropLineIncludeLinks { get; set; } = false;
    public bool CropLineByViewBorders { get; set; } = false;
    public bool CropLineByViewBordersTop { get; set; } = true;
    public bool CropLineByViewBordersBottom { get; set; } = true;
    public bool CropLineByViewBordersLeft { get; set; } = true;
    public bool CropLineByViewBordersRight { get; set; } = true;
    public double CropLineA0 { get; set; } = 60;
    public double CropLineA1 { get; set; } = 60;
    public double CropLineA2 { get; set; } = 60;
    public int CIGroupTagTypeIntId { get; set; } = -1;
    public int TextNoteTypeIntId { get; set; } = -1;
}
