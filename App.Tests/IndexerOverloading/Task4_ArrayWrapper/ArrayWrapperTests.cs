using System;

namespace App.IndexerOverloading.Task4_ArrayWrapper
{
    public class ArrayWrapper<T>
    {
        private readonly T[] _array;

        public ArrayWrapper(T[] array)
        {
            _array = array ?? throw new ArgumentNullException(nameof(array));
        }

        public int Length => _array.Length;

        public T this[int index]
        {
            get
            {
                ValidateIndex(index);
                return _array[index];
            }
            set
            {
                ValidateIndex(index);
                _array[index] = value;
            }
        }

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= _array.Length)
                throw new IndexOutOfRangeException($"Индекс {index} вне диапазона 0..{_array.Length - 1}");
        }
    }
}