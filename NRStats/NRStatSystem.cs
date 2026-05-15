using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using NerdingRoom.Scripts.Core.NRHandles;
using UnityEngine;
using UnityEngine.Events;

namespace NerdingRoom.Scripts.Core.NRStats
{
    [Serializable]
    public class NRStat
    {
        public UnityEvent OnValueUpdated = new();
        
        public NRStat(NRHandle inHandle, double value)
        {
            Name = inHandle;
            _baseValue = value;
        }
        
        public NRStat(NRHandle inHandle, float value)
        {
            Name = inHandle;
            _baseValue = value;
        }
        
        public readonly NRHandle Name;
        
        private double _baseValue;
        private double _calculatedValue;
        
        private double _calculatedAdd;
        private double _calculatedMultiply;
        private double _calculatedAdditiveMultiply;

        private bool _isDirty = true;
        
        private Dictionary<string, NRModifier> _modifiers = new();

#if UNITY_EDITOR
        public override string ToString()
        {
            if (_isDirty)
            {
                CalculateValue();
            }
            return $"{Name}: Base={_baseValue}, " +
                   $"Add={_calculatedAdd}, Mul={_calculatedMultiply}, " +
                   $"AddMul={_calculatedAdditiveMultiply}, Final={_calculatedValue}";
        }
#endif
        private void BroadcastValueUpdated()
        {
            OnValueUpdated.Invoke();
        }
        
        public void UpdateBaseValue(double inBaseValue)
        {
            if (Math.Abs(_baseValue - inBaseValue) < Double.Epsilon)
            {
                return;
            }
            _baseValue = inBaseValue;
            _isDirty = true;
            BroadcastValueUpdated();
        }
        
        public void UpdateBaseValue(NRStat inOtherStat)
        {
            UpdateBaseValue(inOtherStat._baseValue);
        }
        
        public void AddOrUpdateModifier(NRModifier modifier)
        {
            _modifiers[modifier.Name] = modifier;
            _isDirty = true;
            BroadcastValueUpdated();
        }

        public void Add(string name, double value)
        {
            AddOrUpdateModifier(new NRModifier(name, NRModifier.ModifierType.Add, value));
        }
        
        public void Multiply(string name, double value)
        {
            AddOrUpdateModifier(new NRModifier(name, NRModifier.ModifierType.Multiply, value));
        }

        public void AddMult(string name, double value)
        {
            AddOrUpdateModifier(new NRModifier(name, NRModifier.ModifierType.AdditiveMultiply, value));
        }
        
        public void RemoveModifier(string name)
        {
            if (_modifiers.Remove(name))
            {
                _isDirty = true;
                BroadcastValueUpdated();
            }
        }
        
        public double GetCalculatedValue()
        {
            if (_isDirty)
            {
                CalculateValue();
            }
            return _calculatedValue;
        }

        private void CalculateValue()
        {
            _calculatedAdd = 0.0f;
            _calculatedMultiply = 1.0f;
            _calculatedAdditiveMultiply = 0.0f;
            foreach (var modifier in _modifiers)
            {
                switch (modifier.Value.Type)
                {
                    case NRModifier.ModifierType.Add:
                    {
                        _calculatedAdd += modifier.Value.Value;
                        break;
                    }
                    case NRModifier.ModifierType.Multiply:
                    {
                        _calculatedMultiply *= modifier.Value.Value;
                        break;
                    }
                    case NRModifier.ModifierType.AdditiveMultiply:
                    {
                        _calculatedAdditiveMultiply += modifier.Value.Value;
                        break;
                    }
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            
            _calculatedValue = (_baseValue + _calculatedAdd) * _calculatedMultiply * (1 + _calculatedAdditiveMultiply);
            
            _isDirty = false;
        }
    }

    [Serializable]
    public class NRModifier
    {
        public enum ModifierType
        {
            Add,
            Multiply,
            AdditiveMultiply
        }

        public NRModifier(string inName, ModifierType inType, double inValue)
        {
            Name = inName;
            Type = inType;
            Value = inValue;
        }
        
        public string Name = "default";
        public ModifierType Type;
        public double Value;
    }

    [Serializable]
    public struct NRStatModifierPackage
    {
        public NRHandleRef TargetStat;
        public NRHandleRef EntityHandle;
        public NRModifier Modifier;

        public bool TryApply(NRStatSystem StatSystem)
        {
            NRStat Stat = StatSystem.GetStat(TargetStat.Get(), EntityHandle.Get());
            if (Stat == null)
            {
                return false;
            }
            Stat.AddOrUpdateModifier(Modifier);
            return true;
        }
    }

    [Serializable]
    public class NRStatContainer
    {
        private Dictionary<string, NRStat> _stats = new();

        public NRStat AddOrUpdateStat(NRStat inStat)
        {
            if (!_stats.TryAdd(inStat.Name.Name, inStat))
            {
                _stats[inStat.Name.Name].UpdateBaseValue(inStat);
            }
            return _stats[inStat.Name.Name];
        }

        public void RemoveStat(string name)
        {
            _stats.Remove(name);
        }

        public double? TryGetValue(string name)
        {
            if (!_stats.ContainsKey(name))
            {
                return null;
            }

            return _stats[name].GetCalculatedValue();
        }

        public NRStat GetStat(string name)
        {
            if (_stats.ContainsKey(name))
            {
                return _stats[name];
            }

            return null;
        }

        public NRStat GetStat(NRHandle handle)
        {
            return GetStat(handle.Name);
        }
    }
    
    public class NRStatSystem : Utility.Singleton<NRStatSystem>
    {
        [SerializeField]
        private NRStatContainer globalStats = new();
        
        // TODO: SaveLoad support
        private Dictionary<NRHandle, NRStatContainer> entityStats = new();
        
        public void RegisterEntity(NRHandle entity)
        {
            entityStats.Add(entity, new NRStatContainer());
        }

        [CanBeNull]
        public NRStat AddStat(NRStat inStat, NRHandle entity = new NRHandle()) 
        {
            if (!entity.IsValid())
            {
                return globalStats.AddOrUpdateStat(inStat);
            }

            if (!entityStats.TryGetValue(entity, out var container))
            {
                return null;
            }
            
            return container.AddOrUpdateStat(inStat);
        }
        
        public double? TryGetValue(string statName, NRHandle entity = new NRHandle()) 
        {
            if (!entity.IsValid())
            {
                return globalStats.TryGetValue(statName);
            }

            return entityStats.TryGetValue(entity, out var container) ? container.TryGetValue(statName) : null;
        }

        public double? TryGetValue(NRHandle inNrHandle, NRHandle entity = new NRHandle())
        {
            return TryGetValue(inNrHandle.Name, entity);
        }

        public double GetDouble(NRHandle inNrHandle, double fallback = 0.0, NRHandle entity = new NRHandle())
        {
            return TryGetValue(inNrHandle, entity) ?? fallback; 
        }

        public int GetInt(NRHandle inNrHandle, int defaultValue = 0, NRHandle entity = new NRHandle()) 
        {
            return (int)GetDouble(inNrHandle, defaultValue, entity);
        }
        
        public bool HasStat(NRHandle handle, NRHandle entity = new NRHandle())
        {
            return TryGetValue(handle, entity).HasValue;
        }

        public NRStat GetStat(NRHandle handle, NRHandle entity = new NRHandle())
        {
            if (!entity.IsValid())
            {
                return globalStats.GetStat(handle);
            }

            return entityStats.TryGetValue(entity, out var container) ? container.GetStat(handle) : null;
        }
    }
}