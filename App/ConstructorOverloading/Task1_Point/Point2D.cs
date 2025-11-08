namespace App.ConstructorOverloading.Task1_Point;

public class Point2D
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public Point2D()
    {
        X = 0;
        Y = 0;
    }

    public Point2D(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Point2D(string s)
    {
        if (string.IsNullOrEmpty(s))
            throw new FormatException("Input string cannot be null or empty");

        var parts = s.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length != 2)
            throw new FormatException("Input string must contain exactly two parts separated by ';'");

        if (!int.TryParse(parts[0], out int x) || !int.TryParse(parts[1], out int y))
            throw new FormatException("Invalid number format");

        X = x;
        Y = y;
    }

    public Point2D(Point2D other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        X = other.X;
        Y = other.Y;
    }
}