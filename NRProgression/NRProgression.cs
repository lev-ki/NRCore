using System;
using System.Collections;
using System.Collections.Generic;
using NerdingRoom.Scripts.Core.NRGameResources;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRStats;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace NerdingRoom.Scripts.Core.NRProgression
{
    public enum NRProgressionConditionType
    {
        Equal,
        NotEqual,
        LessThan,
        LessThanOrEqual,
        GreaterThan,
        GreaterThanOrEqual,
    }
    
    [Serializable]
    public class NRProgressionStatCondition
    {
        [NRHandleFilter("Snow")]
        public NRHandleRef StatHandle;

        public double StatValue;
        
        public NRProgressionConditionType Type = NRProgressionConditionType.GreaterThan;

        public double Tolerance = 0.0001f;

        public bool Evaluate()
        {
            double statValue = NRStatSystem.Instance.GetDouble(StatHandle.Get());
            return Type switch
            {
                NRProgressionConditionType.Equal => Math.Abs(statValue - StatValue) < Tolerance,
                NRProgressionConditionType.NotEqual => Math.Abs(statValue - StatValue) > Tolerance,
                NRProgressionConditionType.LessThan => statValue < StatValue,
                NRProgressionConditionType.LessThanOrEqual => statValue <= StatValue,
                NRProgressionConditionType.GreaterThan => statValue > StatValue,
                NRProgressionConditionType.GreaterThanOrEqual => statValue >= StatValue,
                _ => false
            };
        }
    }

    [Serializable]
    public class NRProgressionResourceCondition
    {
        [NRHandleFilter("Resource")]
        public NRHandleRef ResourceHandle;

        public double ResourceValue;
        
        public NRProgressionConditionType Type = NRProgressionConditionType.GreaterThan;

        public double Tolerance = 0.0001f;

        public bool Evaluate()
        {
            double resourceValue = NRGameResourceManager.Instance.Get<double>(ResourceHandle.Get());
            
            return Type switch
            {
                NRProgressionConditionType.Equal => Math.Abs(resourceValue - ResourceValue) < Tolerance,
                NRProgressionConditionType.NotEqual => Math.Abs(resourceValue - ResourceValue) > Tolerance,
                NRProgressionConditionType.LessThan => resourceValue < ResourceValue,
                NRProgressionConditionType.LessThanOrEqual => resourceValue <= ResourceValue,
                NRProgressionConditionType.GreaterThan => resourceValue > ResourceValue,
                NRProgressionConditionType.GreaterThanOrEqual => resourceValue >= ResourceValue,
                _ => false
            };
        }
    }
    
    [Serializable]
    public class NRProgressionEffect
    {
        public string Name;
        
        public NRProgressionStatCondition[] StatConditions;
        public NRProgressionResourceCondition[] ResourceConditions;

        public UnityEvent OnUnlocked;
        
        public LocalizedString UnlockMessage;
        
        public List<NRStatModifierPackage> StatModifiers = new();

        public void TryUnlock()
        {
            if (hasBeenUnlocked)
            {
                return;
            }

            
            foreach (NRProgressionStatCondition statCondition in StatConditions)
            {
                if (!statCondition.Evaluate())
                {
                    return;
                }
            }

            foreach (NRProgressionResourceCondition resourceCondition in ResourceConditions)
            {
                if (!resourceCondition.Evaluate())
                {
                    return;
                }
            }

            Unlock();
        }

        private void Unlock()
        {
            foreach (NRStatModifierPackage package in StatModifiers)
            {
                NRStat stat = NRStatSystem.Instance.GetStat(package.TargetStat.Get(), package.EntityHandle.Get());
                if (stat == null)
                {
                    continue;
                }

                stat.AddOrUpdateModifier(package.Modifier);
            }
            
            NRNotificationSystem.NRNotificationSystem.ShowSimpleNotification(UnlockMessage);
            
            OnUnlocked.Invoke();
            hasBeenUnlocked = true;
        }


        private bool hasBeenUnlocked = false;
    }
    
    public class NRProgression : Utility.Singleton<NRProgression>
    {
        public List<NRProgressionEffect> ProgressionEffects = new();
        public Dictionary<string, NRProgressionEffect> LookupTable = new();

        private void Start()
        {
            StartCoroutine(EvaluateAll());
        }

        private IEnumerator EvaluateAll()
        {
            while (true)
            {
                foreach (NRProgressionEffect effect in ProgressionEffects)
                {
                    effect.TryUnlock();
                }
                yield return new WaitForSeconds(0.5f);
            }
        }

        public void PrintDebugMessage(string message)
        {
            Debug.Log($"[NRProgression] {message}");
        }

        public static void TestStaticFunction()
        {
            
        }
    }
}
