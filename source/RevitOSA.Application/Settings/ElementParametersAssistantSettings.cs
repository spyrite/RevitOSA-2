namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки помощника по заполнению параметров.
/// </summary>
public class ElementParametersAssistantSettings
{
    public bool PIdentityZoneAllowToSetValue { get; set; } = true;
    public bool PIdentitySectionAllowToSetValue { get; set; } = true;
    public bool PMarkConstructionAllowToSetValue { get; set; } = true;
    public bool PIdentityNameAllowToSetValue { get; set; } = false;
    public bool BIPPhasesPhaseCreatedAllowToSetValue { get; set; } = true;
    public bool BIPIdentityWorksetAllowToSetValue { get; set; } = true;
    public bool PIdentityMainElementAllowToSetValue { get; set; } = false;
    public string PIdentityZoneDefaultValue { get; set; } = "";
    public string PIdentitySectionDefaultValue { get; set; } = "";
    public string PMarkConstructionDefaultValue { get; set; } = "";
    public string PIdentityNameDefaultValue { get; set; } = "";
    public int BIPPhasesPhaseCreatedDefaultValue { get; set; } = -1;
    public int BIPIdentityWorksetDefaultValue { get; set; } = -1;
    public bool PIdentityMainElementDefaultValue { get; set; } = false;
    public bool BIPPhasesPhaseCreatedEnableDefaultValue { get; set; } = false;
    public bool BIPIdentityWorksetEnableDefaultValue { get; set; } = false;
    public bool PIdentityMainElementEnableDefaultValue { get; set; } = false;
    public bool PIdentityNameEnableDefaultValue { get; set; } = false;
    public bool PIdentitySectionEnableDefaultValue { get; set; } = false;
    public bool PIdentityZoneEnableDefaultValue { get; set; } = false;
    public bool PMarkConstructionEnableDefaultValue { get; set; } = false;
    public bool SettingsFormCallAfterEverySelection { get; set; } = false;
    public bool PPStandartItemAllowToSetValue { get; set; } = true;
    public bool PPStandartItemEnableDefaultValue { get; set; } = false;
    public bool PPStandartItemDefaultValue { get; set; } = false;
    public string PIdentityLevelDefaultValue { get; set; } = "Этаж 1";
    public bool PIdentityLevelEnableDefaultValue { get; set; } = false;
    public bool PIdentityLevelAllowToSetValue { get; set; } = false;
    public int PPNumberOfLevelDefaultValue { get; set; } = 1;
    public bool PPNumberOfLevelAllowToSetValue { get; set; } = false;
    public bool PPNumberOfLevelEnableDefaultValue { get; set; } = false;
    public bool PDimsElevationAllowToSetValue { get; set; } = false;
    public int PPNumberOfColDefaultValue { get; set; } = 0;
    public bool PPNumberOfColAllowToSetValue { get; set; } = false;
    public bool PPNumberOfColEnableDefaultValue { get; set; } = false;
}
