// Задача: Перегрузка индексаторов — MultiKeyDictionary
// Реализуйте два индексатора: по ключу и по паре (category, key).
// При чтении отсутствующих ключей кидайте KeyNotFoundException.

namespace App.IndexerOverloading.Task1_SimpleDictionary;

public class MultiKeyDictionary
{
    private readonly Dictionary<string, int> _simpleDict = new();
    private readonly Dictionary<(string, string), int> _compositeDict = new();

    // Индексатор по одному ключу
    public int this[string key]
    {
        get
        {
            if (_simpleDict.TryGetValue(key, out int value))
                return value;
            throw new KeyNotFoundException();
        }
        set => _simpleDict[key] = value;
    }

    // Индексатор по категории и ключу
    public int this[string category, string key]
    {
        get
        {
            var compositeKey = (category, key);
            if (_compositeDict.TryGetValue(compositeKey, out int value))
                return value;
            throw new KeyNotFoundException();
        }
        set
        {
            var compositeKey = (category, key);
            _compositeDict[compositeKey] = value;
        }
    }
}