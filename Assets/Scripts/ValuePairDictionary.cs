using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ValuePair<TKey, TValue>
{
    public TKey Key;
    public TValue Value;
}

[Serializable]
public class ValuePairDictionary<TKey, TValue> : ISerializationCallbackReceiver
{
    public List<ValuePair<TKey, TValue>> pairList = new();

    private Dictionary<TKey, TValue> _dictionary = new();

    public void OnBeforeSerialize() { }

    public void OnAfterDeserialize()
    {
        _dictionary = new Dictionary<TKey, TValue>();
        foreach (var valuePair in pairList)
            _dictionary[valuePair.Key] = valuePair.Value;
    }

    public TValue this[TKey key] => _dictionary[key];

    public bool TryGetValue(TKey key, out TValue value) => _dictionary.TryGetValue(key, out value);

    public bool ContainsKey(TKey key) => _dictionary.ContainsKey(key);

    public int Count => _dictionary.Count;
}
