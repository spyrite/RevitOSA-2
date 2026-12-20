using System.Collections.Generic;

namespace RevitOSA.Common.References;

/// <summary>
///     Маппинг "формат бумаги" → "ширинаxвысота" в мм.
///     Лист: зависит только от .NET.
/// </summary>
public static class PrintSettings
{
    /// <summary>
    ///     Словарь маппинга форматов бумаги к размерам в мм.
    /// </summary>
    public static readonly Dictionary<string, string> Formats = new()
    {
        { "A0", "1189x841" },
        { "A0x2", "1682x1189" },
        { "A0x3", "2523x1189" },
        { "A1", "841x594" },
        { "A1x3", "1782x841" },
        { "A1x4", "2376x841" },
        { "A2", "594x420" },
        { "A2x3", "1260x594" },
        { "A2x4", "1680x594" },
        { "A2x5", "2100x594" },
        { "A3", "420x297" },
        { "A3x3", "891x420" },
        { "A3x4", "1188x420" },
        { "A3x5", "1485x420" },
        { "A3x6", "1782x420" },
        { "A3x7", "2079x420" },
        { "A4", "297x210" },
        { "A4x3", "630x297" },
        { "A4x4", "840x297" },
        { "A4x5", "1050x297" },
        { "A4x6", "1260x297" },
        { "A4x7", "1470x297" },
        { "A4x8", "1680x297" },
        { "A4x9", "1890x297" }
    };

    /// <summary>
    ///     Возвращает размер формата бумаги в мм (ширинаxвысота).
    /// </summary>
    /// <param name="format">Формат бумаги (например, "A4").</param>
    /// <returns>Размер в формате "ширинаxвысота" или null, если не найден.</returns>
    public static string? GetSize(string format)
    {
        return Formats.TryGetValue(format, out string? size) ? size : null;
    }
}
