namespace RevitOSA.Application.Settings;

/// <summary>
///     Настройки армирования (контейнеры, трансфер, параметры).
/// </summary>
public class ReinforcementSettings
{
    public string ContainerPartitionName { get; set; } = "";
    public string ContainerTypeName { get; set; } = "";
    public bool ContainerKeepSourceRebars { get; set; } = false;
    public bool ReinfTranferRebars { get; set; } = true;
    public bool ReinfTranferRebarsInParts { get; set; } = true;
    public bool ReinfTranferRebarContainers { get; set; } = true;
    public bool ReinfTranferARs { get; set; } = true;
    public bool ReinfTranferAIs { get; set; } = true;
    public bool ReinfTranferCIs { get; set; } = true;
    public string ContainerMark { get; set; } = "";
    public string ContainerName { get; set; } = "";
    public double CIStep { get; set; } = 600;
    public int CIFamilyIntId { get; set; } = -1;
    public double CISmallWallAccuracy { get; set; } = 250;
    public double CIConcreteCatchAccuracy { get; set; } = 10;
    public double CIBottomAlign { get; set; } = 600;
    public int ReinfVoidsXTypeIntId { get; set; } = -1;
    public int ReinfVoidsYTypeIntId { get; set; } = -1;
    public double ReinfVoidsXStep { get; set; } = 50;
    public double ReinfVoidsYStep { get; set; } = 50;
    public int ReinfVoidsXN { get; set; } = 2;
    public int ReinfVoidsYN { get; set; } = 2;
    public string ReinfRClass { get; set; } = "A500";
    public int ReinfStudsTypeIntId { get; set; } = -1;
    public double ReinfColumnsStirrupStep { get; set; } = 200;
    public double ReinfBeamsStirrupStep { get; set; } = 200;
    public int ReinfWallsXTypeIntId { get; set; } = -1;
    public int ReinfWallsYTypeIntId { get; set; } = -1;
    public int ReinfColumnsStirrupTypeIntId { get; set; } = -1;
    public int ReinfBeamStirrupTypeIntId { get; set; } = -1;
    public double ReinfWallsXBottomCenterAlign { get; set; } = 50;
    public double ReinfWallsRebarCoverEdge { get; set; } = 15;
    public double ReinfColumnsYEdgeCenterAlign { get; set; } = 50;
    public double ReinfStudsStep { get; set; } = 400;
    public double ReinfWallsXCenterPreCenterAlign { get; set; } = 80;
    public double ReinfWallsYEdgeStep { get; set; } = 100;
    public double ReinfWallsYEdgeCenterAlign { get; set; } = 50;
    public double ReinfWallsYStep { get; set; } = 200;
    public double ReinfWallsXStep { get; set; } = 200;
    public int ReinfColumnsYTypeIntId { get; set; } = -1;
    public int ReinfColumnsYN { get; set; } = 8;
}
