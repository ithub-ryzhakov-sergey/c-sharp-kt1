using System.Globalization;

namespace App.MethodOverloading.Task2_ParseOverloads;

public static class NumberParser
{
    public static int Parse(string s)
    {
        return int.Parse(s);
    }

    public static int Parse(string s, int defaultValue)
    {
        return int.TryParse(s, out int result) ? result : defaultValue;
    }

    public static int Parse(string s, NumberStyles style, IFormatProvider provider)
    {
        return int.Parse(s, style, provider);
    }
}