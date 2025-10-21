// Задача: Перегрузка конструкторов — IntMatrix
// Реализуйте класс IntMatrix с перегруженными конструкторами согласно README.
// Рекомендуется использовать цепочки конструкторов для устранения дублирования кода.

namespace App.ConstructorOverloading.Task2_Matrix;

public class IntMatrix
{
    // Размеры матрицы
    public int RowCount { get; }
    public int ColCount { get; }
    private readonly int[,] _data;

    // Индексатор для проверки значений в тестах
    public int this[int row, int col]
    {
        get => _data[row, col];
    }

    // Конструктор (rows, cols) — заполняет нулями
    public IntMatrix(int rows, int cols)
    {
        if (rows <= 0 || cols <= 0)
            throw new ArgumentException("Размеры матрицы должны быть положительными числами");

        RowCount = rows;
        ColCount = cols;
        _data = new int[rows, cols];
   
    }

    // Конструктор из прямоугольного массива
    public IntMatrix(int[,] data) : this(data?.GetLength(0) ?? 0, data?.GetLength(1) ?? 0)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        for (int i = 0; i < RowCount; i++)
            for (int j = 0; j < ColCount; j++)
                _data[i, j] = data[i, j];
    }

   
    public IntMatrix(int[][] data) : this(data?.Length ?? 0, data?[0]?.Length ?? 0)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));
        if (data.Length == 0)
            throw new ArgumentException("Массив не может быть пустым");

      
        int expectedCols = data[0].Length;
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i] == null)
                throw new ArgumentException($"Строка {i} не может быть null");
            if (data[i].Length != expectedCols)
                throw new ArgumentException("Все строки должны быть одинаковой длины");
        }

       
        for (int i = 0; i < RowCount; i++)
            for (int j = 0; j < ColCount; j++)
                _data[i, j] = data[i][j];
    }
}