using System;
using System.Collections.Generic;

namespace App.IndexerOverloading.Task1_SimpleDictionary;

public class MultiKeyDictionary
{
    // Внутреннее хранилище для двух типов ключей
    private readonly Dictionary<string, int> _singleKeyDict = new();
    private readonly Dictionary<(string category, string key), int> _compoundKeyDict = new();

    // Индексатор по одному ключу
    public int this[string key]
    {
        get
        {
            if (key == null)
                throw new KeyNotFoundException("Ключ не может быть null.");

            if (!_singleKeyDict.TryGetValue(key, out int value))
                throw new KeyNotFoundException($"Ключ '{key}' не найден.");

            return value;
        }
        set
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key), "Ключ не может быть null.");

            _singleKeyDict[key] = value;
        }
    }

    // Индексатор по категории и ключу
    public int this[string category, string key]
    {
        get
        {
            if (category == null)
                throw new KeyNotFoundException("Категория не может быть null.");
            if (key == null)
                throw new KeyNotFoundException("Ключ не может быть null.");

            var compoundKey = (category, key);
            if (!_compoundKeyDict.TryGetValue(compoundKey, out int value))
                throw new KeyNotFoundException($"Ключ ('{category}', '{key}') не найден.");

            return value;
        }
        set
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category), "Категория не может быть null.");
            if (key == null)
                throw new ArgumentNullException(nameof(key), "Ключ не может быть null.");

            _compoundKeyDict[(category, key)] = value;
        }
    }
}