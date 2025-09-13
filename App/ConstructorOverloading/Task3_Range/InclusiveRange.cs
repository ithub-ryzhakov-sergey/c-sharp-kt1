using System;

namespace App.ConstructorOverloading.Task3_Range;

public class InclusiveRange
{
    public int Start { get; private set; }
    public int End { get; private set; }

    // Конструктор (start, end)
    public InclusiveRange(int start, int end)
    {
        if (start > end)
            throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be greater than end.");

        Start = start;
        End = end;
    }

    // Конструктор из одного числа
    public InclusiveRange(int single)
        : this(single, single) // Цепочка конструкторов — избегаем дублирования
    {
    }

    // Конструктор из строки "start..end"
    public InclusiveRange(string s)
    {
        if (s == null)
            throw new FormatException("Строка не может быть null.");

        string trimmed = s.Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new FormatException("Пустая строка или только пробелы.");

        // Разбиваем по ".." — это разделитель
        string[] parts = trimmed.Split(new string[] { ".." }, StringSplitOptions.None);
        if (parts.Length != 2)
            throw new FormatException($"Ожидается формат 'start..end', получено: '{s}'");

        string startStr = parts[0].Trim();
        string endStr = parts[1].Trim();

        if (!int.TryParse(startStr, out int start) || !int.TryParse(endStr, out int end))
            throw new FormatException($"Невозможно распарсить числа из строки: '{s}'");

        // Проверяем границы — используем уже существующий конструктор
        // Это гарантирует единое поведение с другими конструкторами
        this.Start = start;
        this.End = end;

        if (start > end)
            throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be greater than end.");
    }
}