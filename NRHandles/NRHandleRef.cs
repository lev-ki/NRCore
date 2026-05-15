using System;
using MyBox;

namespace NerdingRoom.Scripts.Core.NRHandles
{
    [System.Serializable]
    public struct NRHandleRef : IEquatable<NRHandleRef>
    {
        public NRHandleSO handleSO;
        [ConditionalField(nameof(handleSO), inverse: true)]
        public NRHandle customHandle;

        public NRHandleRef(NRHandleSO handleSO)
        {
            this.handleSO = handleSO;
            customHandle = default;
        }

        public NRHandleRef(NRHandle handle)
        {
            customHandle = handle;
            handleSO = null;
        }

        public readonly NRHandle Get()
        {
            if (handleSO)
            {
                return handleSO.Handle;
            }

            return customHandle;
        }

        public bool IsValid()
        {
            return handleSO != null ||  customHandle.IsValid();
        }
        
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            NRHandle handle = Get();
            
            if (obj is NRHandle other)
            {
                return handle.Equals(other);
            }
            if (obj is NRHandleSO otherHandleSO)
            {
                return handle.Equals(otherHandleSO.Handle);
            }

            if (obj is NRHandleRef otherRef)
            {
                return handle.Equals(otherRef.Get());
            }
            
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(handleSO, customHandle);
        }

        public bool Equals(NRHandleRef other)
        {
            return Get().Equals(other.Get());
        }
    }
}