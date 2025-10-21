// Задача: Перегрузка индексаторов — Grid<T>
// Реализуйте индексаторы: [row, col], по структуре Cell и по одномерному индексу [index] (row-major).

namespace App.IndexerOverloading.Task2_TwoDimGrid;

public readonly struct Cell
{
    public int Row { get; }
    public int Col { get; }
    public Cell(int row, int col)
    {
        Row = row;
        Col = col;
    }
}

public class Grid<T>
{
    public int Rows { get; }
    public int Cols { get; }
    private readonly T[,] _data;

    public Grid(int rows, int cols)
    {
        Rows = rows;
        Cols = cols;
        _data = new T[rows, cols];
    }

    public T this[int row, int col]
    {
        get
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Cols)
                throw new IndexOutOfRangeException();
            return _data[row, col];
        }
        set
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Cols)
                throw new IndexOutOfRangeException();
            _data[row, col] = value;
        }
    }

    public T this[Cell cell]
    {
        get => this[cell.Row, cell.Col];
        set => this[cell.Row, cell.Col] = value;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= Rows * Cols)
                throw new IndexOutOfRangeException();

            int row = index / Cols;
            int col = index % Cols;
            return this[row, col];
        }
        set
        {
            if (index < 0 || index >= Rows * Cols)
                throw new IndexOutOfRangeException();

            int row = index / Cols;
            int col = index % Cols;
            this[row, col] = value;
        }
    }
}