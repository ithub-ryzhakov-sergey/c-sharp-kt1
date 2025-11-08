using System;

namespace App.IndexerOverloading.Task4_ArrayWrapper;

public class ArrayWrapper<T>
{
    private readonly T[] _items;

    public ArrayWrapper(T[] items)
    {
        _items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public int Length => _items.Length;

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