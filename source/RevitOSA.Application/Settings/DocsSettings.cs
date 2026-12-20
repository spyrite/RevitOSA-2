namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки документа (пользователь, пути, печать).
/// </summary>
public class DocsSettings
{
    public string UserSurname { get; set; } = "";
    public string StructureTabSwitchPosition { get; set; } = "";
    public string TransferFilePath { get; set; } = "";
    public int PrintSettingsColorDepth { get; set; } = 0;
    public int FamiliesStructClassAddStandardParametersFor { get; set; } = 1;
    public bool FamiliesStructClassDeterminateAuto { get; set; } = false;
}
