namespace App.ConstructorOverloading.Task1_Point;

public class Point2D
{
    // Координаты точки. Сделаны только для чтения снаружи.
    public int X { get; private set; }
    public int Y { get; private set; }

    // Конструктор по умолчанию: (0,0)
    public Point2D()
        : this(0, 0)
    {
    }

    // Конструктор координат
    public Point2D(int x, int y)
    {
        X = x;
        Y = y;
    }

    // Конструктор из строки "x;y" (пробелы допустимы)
    public Point2D(string s)
    {
        if (s == null)
            throw new FormatException("Строка не может быть null.");

        string trimmed = s.Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new FormatException("Пустая строка или только пробелы.");

        string[] parts = trimmed.Split(';');
        if (parts.Length != 2)
            throw new FormatException($"Ожидается формат 'x;y', получено {parts.Length} частей.");

        if (!int.TryParse(parts[0], out int x) || !int.TryParse(parts[1], out int y))
            throw new FormatException($"Невозможно распарсить координаты из строки: '{s}'");

        X = x;
        Y = y;
    }

    // Конструктор копирования
    public Point2D(Point2D other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "Объект не может быть null.");

        X = other.X;
        Y = other.Y;
    }
}