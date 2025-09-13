using System;
using System.Globalization;

namespace App.MethodOverloading.Task2_ParseOverloads;

public static class NumberParser
{

    public static int Parse(string s)
    {
        if (s == null)
            throw new FormatException("Строка не может быть null.");

        string trimmed = s.Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new FormatException("Пустая строка.");

        return int.Parse(trimmed);
    }


    public static int Parse(string s, int defaultValue)
    {
        if (s == null)
            return defaultValue;

        string trimmed = s.Trim();
        if (string.IsNullOrEmpty(trimmed))
            return defaultValue;

        return int.TryParse(trimmed, out int result) ? result : defaultValue;
    }


    public static int Parse(string s, NumberStyles style, IFormatProvider provider)
    {
        if (s == null)
            throw new FormatException("Строка не может быть null.");



        return int.Parse(s, style, provider);
    }
}