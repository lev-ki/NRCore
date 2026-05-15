using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.Utility
{
    [Serializable]
    public class NRDict<TKey, TValue> : IEnumerable
    {
        [SerializeField]
        private List<TKey> keys = new();
 
        [SerializeReference]
        private List<TValue> values = new();
 
        public NRDict(params (TKey, TValue)[] inputs)
        {
            foreach ((TKey, TValue) input in inputs)
            {
                Add(input.Item1, input.Item2);
            }
        }
 
        public List<TKey> GetKeys()
        {
            return keys;
        }
        
        public List<TValue> GetValues()
        {
            return values;
        }
 
        public void Add(TKey key, TValue value)
        {
            if(keys.Contains(key))
            {
                Debug.LogWarning($"Cant add element, key already exists");
                return;
            }
 
            keys.Add(key);
            values.Add(value);
        }
 
        public void Remove(TKey key)
        {
            if (!keys.Contains(key))
            {
                Debug.LogWarning($"Can't remove value, entry not found");
                return;
            }
 
            int index = keys.IndexOf(key);
            values.RemoveAt(index);
            keys.Remove(key);
        }
 
        public void RemoveAt(int index)
        {
            if (index < 0 || index > values.Count - 1)
            {
                Debug.LogWarning($"Can't remove element, index out of bounds");
                return;
            }
            values.RemoveAt(index);
            keys.RemoveAt(index);
        }
 
        public TValue GetValueAt(int index)
        {
            if (index < 0 || index > values.Count - 1)
            {
                Debug.LogWarning($"Can't get value, index out of bounds");
                return default;
            }
            return values[index];
        }
 
        public TKey GetKeyAt(int index)
        {
            if (index < 0 || index > values.Count - 1)
            {
                Debug.LogWarning($"Can't get key, index out of bounds");
                return default;
            }
            return keys[index];
        }
 
        public void Clear()
        {
            keys.Clear();
            values.Clear();
        }
 
        public void ReplaceKey(TValue value, TKey key)
        {
            if(values.Contains(value))
            {
                keys[values.IndexOf(value)] = key;
                return;
            }
            Debug.LogWarning($"Missing value for replacement");
        }
 
        public bool ContainsKey(TKey key)
        {
            return keys.Contains(key);
        }
 
        public bool ContainsValue(TValue value)
        {
            return values.Contains(value);
        }
 
        public int Count()
        {
            return keys.Count;
        }
 
        //indexer
        public TValue this[TKey key]
        {
            get
            {
                if (ContainsKey(key))
                {
                    return values[keys.IndexOf(key)];
                }
                
                Debug.LogError("Missing Key inside the Dictionary");
                return default;
            }
            set
            {
                if (ContainsKey(key))
                {
                    values[keys.IndexOf(key)] = value;
                }
                else
                {
                    keys.Add(key);
                    values.Add(value);
                }
            }
        }
 
        public KeyValuePair<TKey,TValue> GetAtIndex(int index)
        {
            KeyValuePair<TKey, TValue> pair = new(GetKeyAt(index),GetValueAt(index));
            return pair;
        }
 
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            for (int i = 0; i < keys.Count; i++)
            {
                yield return new KeyValuePair<TKey, TValue>(keys[i], values[i]);
            }
        }
 
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}