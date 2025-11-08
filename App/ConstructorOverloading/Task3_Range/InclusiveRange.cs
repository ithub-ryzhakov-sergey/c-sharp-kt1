namespace App.ConstructorOverloading.Task3_Range;

public class InclusiveRange
{
    public int Start { get; private set; }
    public int End { get; private set; }

    public InclusiveRange(int start, int end)
    {
        if (start > end)
            throw new ArgumentOutOfRangeException(nameof(end), "Start cannot be greater than end");

        Start = start;
        End = end;
    }

    public InclusiveRange(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            throw new FormatException("Input string cannot be null or empty");

        var parts = s.Split("..", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length != 2)
            throw new FormatException("Input string must contain exactly two parts separated by '..'");

        if (!int.TryParse(parts[0], out int start) || !int.TryParse(parts[1], out int end))
            throw new FormatException("Invalid number format");

        if (start > end)
            throw new ArgumentOutOfRangeException(nameof(end), "Start cannot be greater than end");

        Start = start;
        End = end;
    }

    public InclusiveRange(int single) : this(single, single)
    {
    }
}