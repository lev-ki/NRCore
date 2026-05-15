using System;
using NerdingRoom.Scripts.Core.NRHandles;

namespace NerdingRoom.Scripts.Core.NRGameResources.Editor
{
    [Serializable]
    public class NRResourceHandleWrapper
    {
        public NRResourceHandleWrapper(NRHandleSO handle)
        {
            Handle = handle;
        }
        
        [NRHandleFilter("Resource")] public NRHandleSO Handle;
    }
}