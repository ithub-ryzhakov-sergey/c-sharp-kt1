// Задача: Перегрузка конструкторов — Point2D
// Реализуйте класс Point2D с несколькими конструкторами согласно README.

namespace App.ConstructorOverloading.Task1_Point;

public class Point2D
{
    // Координаты точки. Сделаны только для чтения снаружи.ааа
    public int X { get; private set; }
    public int Y { get; private set; }

    // Конструктор по умолчанию: (0,0)
    public Point2D()
    {
        X = 0;
        Y = 0;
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
        if (string.IsNullOrEmpty(s))
            throw new FormatException("Строка не может быть пустой или null");
        // Убираем пробелы и разделяем по точке с запятой
        string cleaned = s.Replace(" ", "");
        string[] parts = cleaned.Split(';');

        if (parts.Length != 2)
            throw new FormatException("Строка должна быть в формате 'x;y'");

        if (!int.TryParse(parts[0], out int x))
            throw new FormatException("Неверный формат координаты X");

        if (!int.TryParse(parts[1], out int y))
            throw new FormatException("Неверный формат координаты Y");

        X = x;
        Y = y;
    }

    // Конструктор копирования
    public Point2D(Point2D other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        X = other.X;
        Y = other.Y;
    }
}