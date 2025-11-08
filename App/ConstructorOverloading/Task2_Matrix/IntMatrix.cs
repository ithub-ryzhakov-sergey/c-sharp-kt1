namespace App.ConstructorOverloading.Task2_Matrix;

public class IntMatrix
{
    private readonly int[,] _data;

    public int RowCount { get; }
    public int ColCount { get; }

    public int this[int row, int col]
    {
        get => _data[row, col];
    }

    public IntMatrix(int rows, int cols)
    {
        if (rows <= 0 || cols <= 0)
            throw new ArgumentException("Rows and columns must be positive");

        RowCount = rows;
        ColCount = cols;
        _data = new int[rows, cols];
    }

    public IntMatrix(int[,] data) : this(data.GetLength(0), data.GetLength(1))
    {
        for (int i = 0; i < RowCount; i++)
        {
            for (int j = 0; j < ColCount; j++)
            {
                _data[i, j] = data[i, j];
            }
        }
    }

    public IntMatrix(int[][] data) : this(data.Length, data.Length > 0 ? data[0].Length : 0)
    {
        if (data.Length == 0)
            return;

        int expectedCols = data[0].Length;
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i].Length != expectedCols)
                throw new ArgumentException("All rows must have the same length");

            for (int j = 0; j < data[i].Length; j++)
            {
                _data[i, j] = data[i][j];
            }
        }
    }
}