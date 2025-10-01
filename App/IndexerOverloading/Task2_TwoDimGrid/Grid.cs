using System;

namespace App.IndexerOverloading.Task2_TwoDimGrid
{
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
        private readonly T[,] _data;

        public int Rows { get; }
        public int Cols { get; }

        public Grid(int rows, int cols)
        {
            if (rows <= 0)
                throw new ArgumentOutOfRangeException(nameof(rows), "Количество строк должно быть положительным числом");
            if (cols <= 0)
                throw new ArgumentOutOfRangeException(nameof(cols), "Количество столбцов должно быть положительным числом");

            Rows = rows;
            Cols = cols;
            _data = new T[rows, cols];
        }

        // Индексатор по двум координатам
        public T this[int row, int col]
        {
            get
            {
                ValidateIndices(row, col);
                return _data[row, col];
            }
            set
            {
                ValidateIndices(row, col);
                _data[row, col] = value;
            }
        }

        // Индексатор по Cell
        public T this[Cell cell]
        {
            get => this[cell.Row, cell.Col];
            set => this[cell.Row, cell.Col] = value;
        }

        // Индексатор по одномерному индексу
        public T this[int index]
        {
            get
            {
                var (row, col) = ConvertIndexToRowCol(index);
                return this[row, col];
            }
            set
            {
                var (row, col) = ConvertIndexToRowCol(index);
                this[row, col] = value;
            }
        }

        private void ValidateIndices(int row, int col)
        {
            if (row < 0 || row >= Rows)
                throw new IndexOutOfRangeException($"Индекс строки {row} вне допустимого диапазона [0..{Rows - 1}]");
            if (col < 0 || col >= Cols)
                throw new IndexOutOfRangeException($"Индекс столбца {col} вне допустимого диапазона [0..{Cols - 1}]");
        }

        private (int row, int col) ConvertIndexToRowCol(int index)
        {
            if (index < 0 || index >= Rows * Cols)
                throw new IndexOutOfRangeException($"Индекс {index} вне допустимого диапазона [0..{Rows * Cols - 1}]");

            int row = index / Cols;
            int col = index % Cols;
            return (row, col);
        }
    }
}