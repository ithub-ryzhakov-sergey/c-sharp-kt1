namespace App.ConstructorOverloading.Task3_Range
{
    public class InclusiveRange
    {
        public int Start { get; private set; }
        public int End { get; private set; }

        // Конструктор (start, end)
        public InclusiveRange(int start, int end)
        {
            if (start > end)
                throw new ArgumentOutOfRangeException(nameof(start), "Начало диапазона не может быть больше конца диапазона.");
            Start = start;
            End = end;
        }

        // Конструктор из одного числа
        public InclusiveRange(int single)
        {
            Start = single;
            End = single;
        }

        // Конструктор из строки "start..end"
        public InclusiveRange(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new ArgumentException("строка пуста или содержит только пробелы", nameof(s));

            // Проверка наличия разделителя ".."
            if (!s.Contains(".."))
                throw new FormatException("строка должна быть в формате 'число..число'");

            var parts = s.Split(new[] { ".." }, StringSplitOptions.None);
            if (parts.Length != 2)
                throw new FormatException("срока должна содержать ровно один разделитель '..'");

            // Удаление пробелов и парсинг чисел
            if (!int.TryParse(parts[0].Trim(), out int start))
                throw new FormatException("Неправильный формат для числа начала диапазона.");
            if (!int.TryParse(parts[1].Trim(), out int end))
                throw new FormatException("неправильный формат для числа конца диапазона.");

            if (start > end)
                throw new ArgumentOutOfRangeException(nameof(start), "Начало диапазона не может быть больше конца диапазона.");

            Start = start;
            End = end;
        }
    }
}