using System;
using System.Collections.Generic;

namespace App.IndexerOverloading.Task1_SimpleDictionary
{
    public class MultiKeyDictionary
    {
        // Внутренние словари для хранения данных
        private readonly Dictionary<string, int> _byKey = new Dictionary<string, int>();
        private readonly Dictionary<(string category, string key), int> _byCategoryAndKey = new Dictionary<(string, string), int>();

        // Индексатор по одному строковому ключу
        public int this[string key]
        {
            get
            {
                if (!_byKey.TryGetValue(key, out int value))
                    throw new KeyNotFoundException($"Ключ '{key}' не найден.");
                return value;
            }
            set
            {
                _byKey[key] = value;
            }
        }

        // Индексатор по категории и ключу
        public int this[string category, string key]
        {
            get
            {
                var combinedKey = (category, key);
                if (!_byCategoryAndKey.TryGetValue(combinedKey, out int value))
                    throw new KeyNotFoundException($"Ключ ('{category}', '{key}') не найден.");
                return value;
            }
            set
            {
                var combinedKey = (category, key);
                _byCategoryAndKey[combinedKey] = value;
            }
        }
    }
}