using System.Collections.Generic;

namespace RevitOSA.Common.References;

/// <summary>
///     Маппинг "ширинаxвысота" → "формат бумаги" (обратный к PrintSettings).
///     Лист: зависит только от .NET.
/// </summary>
public static class AllPaperSizesInversed
{
    /// <summary>
    ///     Словарь маппинга размеров в мм к форматам бумаги.
    /// </summary>
    public static readonly Dictionary<string, string> Sizes = new()
    {
        { "1189x841", "A0" },
        { "1682x1189", "A0x2" },
        { "2523x1189", "A0x3" },
        { "841x594", "A1" },
        { "1782x841", "A1x3" },
        { "2376x841", "A1x4" },
        { "594x420", "A2" },
        { "1260x594", "A2x3" },
        { "1680x594", "A2x4" },
        { "2100x594", "A2x5" },
        { "420x297", "A3" },
        { "891x420", "A3x3" },
        { "1188x420", "A3x4" },
        { "1485x420", "A3x5" },
        { "1782x420", "A3x6" },
        { "2079x420", "A3x7" },
        { "297x210", "A4" },
        { "630x297", "A4x3" },
        { "840x297", "A4x4" },
        { "1050x297", "A4x5" },
        { "1260x297", "A4x6" },
        { "1470x297", "A4x7" },
        { "1680x297", "A4x8" },
        { "1890x297", "A4x9" }
    };

    /// <summary>
    ///     Возвращает формат бумаги по размеру (ширинаxвысота в мм).
    /// </summary>
    /// <param name="size">Размер в формате "ширинаxвысота".</param>
    /// <returns>Формат бумаги или null, если не найден.</returns>
    public static string? GetFormat(string size)
    {
        return Sizes.TryGetValue(size, out string? format) ? format : null;
    }
}
