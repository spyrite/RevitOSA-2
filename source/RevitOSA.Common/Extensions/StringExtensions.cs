using System;
namespace RevitOSA.Common.Extensions;

/// <summary>
///     Extension-методы для string.
///     Заменяют старые статические методы из Sorting.
///     Лист: зависит только от .NET.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    ///     Возвращает числовой порядковый номер из марки вида "Стм-1.2" (для сортировки).
    /// </summary>
    /// <param name="elemMark">Марка элемента.</param>
    /// <returns>Дробный номер; 0, если формат не распознан.</returns>
    public static double GetSortNumber(this string elemMark)
    {
        double ns = 0;
        if (elemMark.Split('-').Length == 2)
        {
            string[] parts = elemMark.Split('-')[^1].Split('.');
            for (int i = 0; i < parts.Length; i++)
                if (int.TryParse(parts[i], out int n)) ns += n * Math.Pow(0.01, i);
        }
        return ns;
    }
}
