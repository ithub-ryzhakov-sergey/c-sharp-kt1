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
        private readonly T[] data;

        public int Rows { get; }
        public int Cols { get; }

        public Grid(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
                throw new ArgumentOutOfRangeException("Rows and Cols must be positive");
            Rows = rows;
            Cols = cols;
            data = new T[rows * cols];
        }
        //helloworld
        public T this[int row, int col]
        {
            get
            {
                CheckRange(row, col);
                return data[row * Cols + col];
            }
            set
            {
                CheckRange(row, col);
                data[row * Cols + col] = value;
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
                if (index < 0 || index >= data.Length)
                    throw new IndexOutOfRangeException();
                return data[index];
            }
            set
            {
                if (index < 0 || index >= data.Length)
                    throw new IndexOutOfRangeException();
                data[index] = value;
            }
        }

        private void CheckRange(int row, int col)
        {
            if (row < 0 || row >= Rows)
                throw new IndexOutOfRangeException();
            if (col < 0 || col >= Cols)
                throw new IndexOutOfRangeException();
        }
    }
}