using System;
using NerdingRoom.Scripts.Core.NRHandles;

namespace NerdingRoom.Scripts.Core.NRStats.Editor
{
    [Serializable]
    public class NRStatHandleWrapper
    {
        public NRStatHandleWrapper(NRHandleSO handle)
        {
            Handle = handle;
        }
        
        [NRHandleFilter("Stat")] public NRHandleSO Handle;
    }
}
