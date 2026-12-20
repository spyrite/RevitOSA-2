namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки моделирования (семейства, сборки, отделка).
/// </summary>
public class ModellingSettings
{
    public int SlabOpeningFamilyIntId { get; set; } = -1;
    public int WallOpeningFamilyIntId { get; set; } = -1;
    public int DoorVoidFamilyIntId { get; set; } = -1;
    public int WindowVoidFamilyIntId { get; set; } = -1;
    public int LintelElementCornerFamilyIntId { get; set; } = -1;
    public int LintelElementBarFamilyIntId { get; set; } = -1;
    public int LintelElementRebarFamilyIntId { get; set; } = -1;
    public int LintelFamilyIntId { get; set; } = -1;
    public bool AICreationIncludeAttachedComponents { get; set; } = false;
    public string FloorDecorTypeBeginsWith { get; set; } = "Отделка";
    public string WallDecorTypeBeginsWith { get; set; } = "Отделка";
    public string CeilingDecorTypeBeginsWith { get; set; } = "Отделка";
}
