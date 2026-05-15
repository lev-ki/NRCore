using NerdingRoom.Scripts.Core.NRHandles;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.NRGameResources
{
    public class NRGameResourceItem : MonoBehaviour
    {
        public NRHandleRef ResourceHandle;
        public double ResourceValue;
        
        public Vector3 TargetLocationOnceCollected;

        protected bool collected = false;

        protected Vector3 initialScale;

        private void Start()
        {
            initialScale = transform.localScale;
        }

        public virtual void Reset()
        {
            if (collected)
            {
                collected = false;    
                transform.localScale = initialScale;
            }
        }
        
        public virtual void CollectResource(Vector3 targetLocation)
        {
            if (collected)
            {
                return;
            }
            TargetLocationOnceCollected = targetLocation;
            collected = true;
        }

        public virtual Bounds GetBounds()
        {
            return new Bounds();
        }
    }
}