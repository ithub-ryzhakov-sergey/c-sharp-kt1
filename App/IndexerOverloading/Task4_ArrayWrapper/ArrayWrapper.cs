// Задача: Перегрузка индексаторов — ArrayWrapper<T>
// Реализуйте класс ArrayWrapper<T> согласно описанию в README.

using System;

namespace App.IndexerOverloading.Task4_ArrayWrapper;

public class ArrayWrapper<T>
{
    private readonly T[] _items;

    // Конструктор принимает массив; при null кидает ArgumentNullException
    public ArrayWrapper(T[] items)
    {
        _items = items ?? throw new ArgumentNullException(nameof(items));
    }

    // Длина массива
    public int Length => _items.Length;

    // Индексатор для чтения/записи с проверкой границ
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _items.Length)
                throw new IndexOutOfRangeException();
            return _items[index];
        }
        set
        {
            if (index < 0 || index >= _items.Length)
                throw new IndexOutOfRangeException();
            _items[index] = value;
        }
    }
}