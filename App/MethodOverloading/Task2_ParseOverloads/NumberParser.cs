// Задача: Перегрузка методов — Parse
// Реализуйте несколько перегруженных методов Parse согласно README.
// Подсказки:
// - используйте int.Parse / int.TryParse
// - учитывайте культуру и NumberStyles

using System.Globalization;

namespace App.MethodOverloading.Task2_ParseOverloads;

public static class NumberParser
{
    /// Разбирает строку в int. При неверном формате должен кидать FormatException
    public static int Parse(string s)
    {
        if (s == null)
            throw new FormatException();

        s = s.Trim();
        if (s.Length == 0)
            throw new FormatException();

        try
        {
            return int.Parse(s, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new FormatException();
        }
        catch (OverflowException)
        {
            throw new FormatException();
        }
    }

    /// Разбирает строку в int. При неверном формате возвращает defaultValue
    public static int Parse(string s, int defaultValue)
    {
        if (s == null)
            return defaultValue;

        s = s.Trim();
        if (s.Length == 0)
            return defaultValue;

        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
            return result;

        return defaultValue;
    }

    /// Разбирает строку с учётом стиля и культуры
    /// ВАЖНО: Эта перегрузка считается дополнительной (*) повышенной сложности (работа с культурами/стилями).
    public static int Parse(string s, NumberStyles style, IFormatProvider provider)
    {
        if (s == null)
            throw new FormatException();

        s = s.Trim();
        if (s.Length == 0)
            throw new FormatException();

        try
        {
            return int.Parse(s, style, provider);
        }
        catch (FormatException)
        {
            throw new FormatException();
        }
        catch (OverflowException)
        {
            throw new FormatException();
        }
    }
}