using System.Globalization;

namespace App.MethodOverloading.Task2_ParseOverloads
{
    public static class NumberParser
    {
        /// Разбирает строку в int. При неверном формате должен кидать FormatException
        public static int Parse(string s)
        {
            if (s == null)
                throw new FormatException("Входная строка не может быть null.");

            s = s.Trim();

            // Используем стандартный Parse с NumberStyles, чтобы учесть +/-
            return int.Parse(s, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }

        /// Разбирает строку в int. При неверном формате возвращает defaultValue
        public static int Parse(string s, int defaultValue)
        {
            if (s == null)
                return defaultValue;

            s = s.Trim();

            int result;
            // TryParse также учитывает +/-
            bool success = int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);

            return success ? result : defaultValue;
        }
    }
}