using System;
using System.Collections.Generic;


namespace App.IndexerOverloading.Task1_SimpleDictionary
{
    public class MultiKeyDictionary
    {
        private readonly Dictionary<string, int> singleKeyDict = new();
        private readonly Dictionary<(string category, string key), int> categoryKeyDict = new();

        public int this[string key]
        {
            get
            {
                if (!singleKeyDict.TryGetValue(key, out var value))
                    throw new KeyNotFoundException($"Key '{key}' not found.");
                return value;
            }
            set
            {
                singleKeyDict[key] = value;
            }
        }

        public int this[string category, string key]
        {
            get
            {
                var compositeKey = (category, key);
                if (!categoryKeyDict.TryGetValue(compositeKey, out var value))
                    throw new KeyNotFoundException($"Key ('{category}', '{key}') not found.");
                return value;
            }
            set
            {
                var compositeKey = (category, key);
                categoryKeyDict[compositeKey] = value;
            }
        }
    }
}