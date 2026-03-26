using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SerializableDictionary<TKey, TValue> : ISerializationCallbackReceiver
{
    public List<TKey> keys = new();
    public List<TValue> values = new();

    private Dictionary<TKey, TValue> _dict;

    public SerializableDictionary() { _dict = new Dictionary<TKey, TValue>(); }

    public void OnBeforeSerialize()
    {
        keys.Clear();
        values.Clear();
        foreach (var kvp in Dict)
        {
            keys.Add(kvp.Key);
            values.Add(kvp.Value);
        }
    }

    public void OnAfterDeserialize()
    {
        _dict = new Dictionary<TKey, TValue>();
        for (int i = 0; i < Math.Min(keys.Count, values.Count); i++)
            _dict[keys[i]] = values[i];
    }

    public Dictionary<TKey, TValue> Dict
    {
        get
        {
            if (_dict == null) 
                _dict = new Dictionary<TKey, TValue>();
                
            return _dict;
        }
    }

    // convenience
    public void Add(TKey key, TValue value) => Dict[key] = value;
    public bool TryGetValue(TKey key, out TValue value) => Dict.TryGetValue(key, out value);
    public TValue this[TKey key]
    {
        get => Dict[key];
        set => Dict[key] = value;
    }
    public bool ContainsKey(TKey key) => Dict.ContainsKey(key);
    public void Remove(TKey key) => Dict.Remove(key);
    public void Clear() => Dict.Clear();
}
