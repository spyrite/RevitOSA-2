using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.DB;

namespace RevitOSA.Common.Tools;

/// <summary>
///     Компараторы и порядковые номера для сортировки элементов/точек/марок.
///     Лист: зависит только от Revit API.
/// </summary>
public static class Sorting
{
    /// <summary>
    ///     Числовой порядковый номер из марки вида «Стм-1.2» (для сортировки).
    /// </summary>
    /// <param name="elemMark">Марка элемента.</param>
    /// <returns>Дробный номер; 0, если формат не распознан.</returns>
    public static double ElemMarkNs(string elemMark)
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

    /// <summary>
    ///     Сравнение XYZ по округлённым (в мм) координатам.
    /// </summary>
    public class XyzCoordsComparer : IComparer<XYZ>
    {
        public int Compare(XYZ? p0, XYZ? p1)
        {
            if (p0 is null || p1 is null) return 0;
            bool c1 = Math.Round(p0.X * 304.8) <= Math.Round(p1.X * 304.8);
            bool c2 = Math.Round(p0.Y * 304.8) <= Math.Round(p1.Y * 304.8);
            bool c3 = Math.Round(p0.Z * 304.8) <= Math.Round(p1.Z * 304.8);
            if (c1 && c2 && c3) return -1;
            if (p0.IsAlmostEqualTo(p1)) return 0;
            return 1;
        }
    }

    /// <summary>
    ///     Полу-числовая сортировка строк (блоки цифр сравниваются численно).
    /// </summary>
    public class SemiNumericComparer : IComparer<string>
    {
        public int Compare(string? s1, string? s2)
        {
            if (double.TryParse(s1, out double i1) && double.TryParse(s2, out double i2))
                return i1.CompareTo(i2);
            string[] text1 = SplitCharsAndNums(s1 ?? "");
            string[] text2 = SplitCharsAndNums(s2 ?? "");
            if (text1.Length > 1 && text2.Length > 1)
                for (int i = 0; i < Math.Max(text1.Length, text2.Length); i++)
                {
                    if (i < text1.Length && i < text2.Length && !string.IsNullOrEmpty(text1[i]) && !string.IsNullOrEmpty(text2[i]))
                    {
                        int pos = string.Compare(text1[i], text2[i], StringComparison.Ordinal);
                        if (pos != 0) return pos;
                    }
                    else if (i >= text1.Length) return -1;
                    else if (i >= text2.Length) return 1;
                }
            return string.Compare(s1, s2, StringComparison.Ordinal);
        }

        private static string[] SplitCharsAndNums(string text)
        {
            if (string.IsNullOrEmpty(text)) return [];
            StringBuilder sb = new();
            for (int i = 0; i < text.Length - 1; i++)
            {
                if ((!char.IsDigit(text[i]) && char.IsDigit(text[i + 1])) || (char.IsDigit(text[i]) && !char.IsDigit(text[i + 1])))
                { sb.Append(text[i]); sb.Append(' '); }
                else sb.Append(text[i]);
            }
            sb.Append(text[^1]);
            return sb.ToString().Split(' ');
        }
    }

    /// <summary>
    ///     Альфа-числовая сортировка (блоки цифр сравниваются численно).
    /// </summary>
    public class AlphaNumericComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x is not string s1 || y is not string s2) return 0;
            int len1 = s1.Length, len2 = s2.Length, m1 = 0, m2 = 0;
            while (m1 < len1 && m2 < len2)
            {
                char[] space1 = new char[len1]; int loc1 = 0;
                char[] space2 = new char[len2]; int loc2 = 0;
                do { space1[loc1++] = s1[m1]; m1++; if (m1 >= len1) break; }
                while (char.IsDigit(s1[m1]) == char.IsDigit(space1[0]));
                do { space2[loc2++] = s2[m2]; m2++; if (m2 >= len2) break; }
                while (char.IsDigit(s2[m2]) == char.IsDigit(space2[0]));
                string str1 = new(space1);
                string str2 = new(space2);
                int result;
                if (char.IsDigit(space1[0]) && char.IsDigit(space2[0]))
                    result = int.Parse(str1).CompareTo(int.Parse(str2));
                else result = string.Compare(str1, str2, StringComparison.Ordinal);
                if (result != 0) return result;
            }
            return len1 - len2;
        }
    }
}
