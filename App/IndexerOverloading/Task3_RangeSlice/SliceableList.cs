
namespace App.IndexerOverloading.Task3_RangeSlice;

public class SliceableList<T>
{
    private readonly List<T> _items;

    public SliceableList()
    {
        _items = new List<T>();
    }

    public SliceableList(IEnumerable<T> source)
    {
        _items = new List<T>(source);
    }

    public int Count => _items.Count;

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _items.Count)
                throw new IndexOutOfRangeException($"Index {index} is out of range [0, {_items.Count - 1}]");
            return _items[index];
        }
        set
        {
            if (index < 0 || index >= _items.Count)
                throw new IndexOutOfRangeException($"Index {index} is out of range [0, {_items.Count - 1}]");
            _items[index] = value;
        }
    }

    public T this[Index index]
    {
        get
        {
            int actualIndex = index.GetOffset(_items.Count);
            if (actualIndex < 0 || actualIndex >= _items.Count)
                throw new IndexOutOfRangeException($"Index {actualIndex} is out of range [0, {_items.Count - 1}]");
            return _items[actualIndex];
        }
        set
        {
            int actualIndex = index.GetOffset(_items.Count);
            if (actualIndex < 0 || actualIndex >= _items.Count)
                throw new IndexOutOfRangeException($"Index {actualIndex} is out of range [0, {_items.Count - 1}]");
            _items[actualIndex] = value;
        }
    }

    public SliceableList<T> this[Range range]
    {
        get
        {
            var (start, length) = range.GetOffsetAndLength(_items.Count);
            var slicedItems = _items.GetRange(start, length);
            return new SliceableList<T>(slicedItems);
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }
}