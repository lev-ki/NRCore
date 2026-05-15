using System;
using MyBox;

#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
#endif

namespace NerdingRoom.Scripts.Core.NRHandles
{
    
    [Serializable]
    public struct NRHandle : IEquatable<NRHandle>
    {
        public string Name;

        public NRHandle(string name)
        {
            Name = name;
        }

        public bool Equals(NRHandle other) => Name == other.Name;
        public bool Equals(NRHandleSO otherSO) => Name == otherSO.Handle.Name;
        public bool Equals(NRHandleRef otherRef) => (otherRef.handleSO && Equals(otherRef.handleSO)) || Equals(otherRef.customHandle);

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }
            
            if (obj is NRHandle other)
            {
                return Equals(other);
            }
            if (obj is NRHandleSO otherHandleSO)
            {
                return Equals(otherHandleSO);
            }

            if (obj is NRHandleRef otherRef)
            {
                return Equals(otherRef);
            }

            return false;
        }

        public override int GetHashCode()
        {
            if (Name.IsNullOrEmpty())
            {
                return 0;
            }

            return Name.GetHashCode();
        }

        public static bool operator ==(NRHandle a, NRHandle b) => a.Equals(b);
        public static bool operator !=(NRHandle a, NRHandle b) => !a.Equals(b);

        public bool IsValid()
        {
            return !Name.IsNullOrEmpty();
        }
    }
}
