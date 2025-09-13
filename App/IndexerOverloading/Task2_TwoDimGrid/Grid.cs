using System;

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

    private readonly T[,] _grid;

    public Grid(int rows, int cols)
    {
        if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows), "Количество строк не может быть отрицательным.");
        if (cols < 0) throw new ArgumentOutOfRangeException(nameof(cols), "Количество столбцов не может быть отрицательным.");

        Rows = rows;
        Cols = cols;
        _grid = new T[rows, cols];
    }

    // Индексатор по [row, col]
    public T this[int row, int col]
    {
        get
        {
            if (row < 0 || row >= Rows)
                throw new IndexOutOfRangeException($"Строка {row} выходит за пределы [0, {Rows - 1}]");
            if (col < 0 || col >= Cols)
                throw new IndexOutOfRangeException($"Столбец {col} выходит за пределы [0, {Cols - 1}]");

            return _grid[row, col];
        }
        set
        {
            if (row < 0 || row >= Rows)
                throw new IndexOutOfRangeException($"Строка {row} выходит за пределы [0, {Rows - 1}]");
            if (col < 0 || col >= Cols)
                throw new IndexOutOfRangeException($"Столбец {col} выходит за пределы [0, {Cols - 1}]");

            _grid[row, col] = value;
        }
    }

    // Индексатор по Cell
    public T this[Cell cell]
    {
        get => this[cell.Row, cell.Col]; // Переиспользуем уже проверенный индексатор!
        set => this[cell.Row, cell.Col] = value;
    }

    // Индексатор по одномерному индексу (row-major)
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= Rows * Cols)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за пределы [0, {Rows * Cols - 1}]");

            int row = index / Cols;
            int col = index % Cols;
            return _grid[row, col];
        }
        set
        {
            if (index < 0 || index >= Rows * Cols)
                throw new IndexOutOfRangeException($"Индекс {index} выходит за пределы [0, {Rows * Cols - 1}]");

            int row = index / Cols;
            int col = index % Cols;
            _grid[row, col] = value;
        }
    }
}