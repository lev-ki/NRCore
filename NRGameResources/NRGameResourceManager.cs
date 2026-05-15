using System;
using System.Collections.Generic;
using NerdingRoom.Scripts.Core.NRHandles;
using UnityEngine.Events;

namespace NerdingRoom.Scripts.Core.NRGameResources
{
    public interface INRGameResource
    {
        NRHandle Handle { get; }
        
        object UntypedValue { get; }

        double AsDouble(); // unified numeric access
        
        void AddDouble(double value);
    }
    
    [Serializable]
    public class NRGameResource<T> : INRGameResource where T : struct, IConvertible
    {
        public NRHandle Handle { get; }

        public T Value;

        public NRGameResource(NRHandle handle, T value = default)
        {
            Handle = handle;
            Value = value;
        }

        public object UntypedValue => Value;

        public double AsDouble()
        {
            return Convert.ToDouble(Value);
        }
        
        public void AddDouble(double delta)
        {
            double result = AsDouble() + delta;

            Value = (T)Convert.ChangeType(result, typeof(T));
        }
    }

    [Serializable]
    public struct NRResourceCost
    {
        public NRHandleRef Handle;
        public double Cost;
    }
    
    public class NRGameResourceManager : Utility.Singleton<NRGameResourceManager>
    {
        public UnityEvent OnResourcesUpdated;

        private readonly Dictionary<NRHandle, INRGameResource> _resources = new();
        
        private void BroadcastResourcesUpdated()
        {
            OnResourcesUpdated.Invoke();
        }
        
        public void Register<T>(NRHandle handle, T initial = default) where T : struct, IConvertible
        {
            _resources[handle] = new NRGameResource<T>(handle, initial);
        }
        
        public T Get<T>(NRHandle handle) where T : struct, IConvertible
        {
            if (_resources.TryGetValue(handle, out var res))
            {
                if (res is NRGameResource<T> typed)
                {
                    return typed.Value;
                }

                // Auto convert if compatible
                return (T)Convert.ChangeType(res.AsDouble(), typeof(T));
            }

            throw new KeyNotFoundException(handle.ToString());
        }
        
        public void Set<T>(NRHandle handle, T value) where T : struct, IConvertible
        {
            if (_resources.TryGetValue(handle, out var res))
            {
                if (res is NRGameResource<T> typed)
                {
                    typed.Value = value;
                }
                else
                {
                    // Convert & overwrite
                    var converted = (T)Convert.ChangeType(value, typeof(T));

                    _resources[handle] = new NRGameResource<T>(handle, converted);
                }

                OnResourcesUpdated?.Invoke();
                return;
            }

            throw new KeyNotFoundException(handle.ToString());
        }

        public void Add<T>(NRHandle handle, T delta) where T : struct, IConvertible
        {
            if (_resources.TryGetValue(handle, out var res))
            {
                res.AddDouble(Convert.ToDouble(delta));

                OnResourcesUpdated?.Invoke();
                return;
            }

            throw new KeyNotFoundException(handle.ToString());
        }
    }
}