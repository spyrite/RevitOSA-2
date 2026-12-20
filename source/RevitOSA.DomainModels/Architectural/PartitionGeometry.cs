namespace RevitOSA.DomainModels.Architectural;

/// <summary>
///     Геометрия перегородки Revit.
///     Перегородка — это Wall с Kind != Structural, поэтому используем WallGeometry.
///     Лист: зависит только от Revit API.
/// </summary>
public class PartitionGeometry(Wall partition) : Structural.WallGeometry(partition)
{
    /// <summary>
    ///     Перегородка Revit.
    /// </summary>
    public Wall Partition { get; } = partition;
}
