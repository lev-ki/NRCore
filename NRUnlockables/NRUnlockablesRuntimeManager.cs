using System.Collections.Generic;
using System.Linq;
using MyBox;
using NerdingRoom.Scripts.Core.NRGameResources;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRStats;
using UnityEngine;
using UnityEngine.Events;

namespace NerdingRoom.Scripts.Core.NRUnlockables
{
    public enum EUnlockableState
    {
        None = 0,
        ParentLocked,
        PriceLocked,
        Unlockable,
        Unlocked
    }
    
    public class NRUnlockablesRuntimeManager : MonoBehaviour
    {
        public NRUnlockablesGraphDefinition GraphDefinition;
        public UnityEvent OnNodeUnlocked;

        public List<NRHandleRef> UnlockedNodes = new();
        
        public List<NRHandleRef> OuterLayer = new();
        
        private void Start()
        {
            UnlockedNodes.Clear();
            OuterLayer.Clear();
            
            ProcessGraph();
        }

        [ButtonMethod]
        public void ProcessGraph()
        {
            if (!GraphDefinition)
            {
                return;
            }
            UnlockedNodes.Clear();
            OuterLayer.Clear();

            UnlockedNodes.Add(GraphDefinition.RootNodeHandle);
            OuterLayer.Add(GraphDefinition.RootNodeHandle);
        }

        [ButtonMethod]
        public void TryUnlockAllOuterChildren()
        {
            foreach (NRHandleRef outerParent in OuterLayer)
            {
                NRUnlockablesGraphDefinition.NRGraphLink ForwardLink = GraphDefinition.FindLink(outerParent);
                if (ForwardLink != null)
                {
                    foreach (NRHandleRef child in ForwardLink.To)
                    {
                        TryUnlockNode(child);
                    }
                }
            }
        }

        public bool TryUnlockNode(NRHandleRef handle)
        {
            if (GetUnlockableState(handle) != EUnlockableState.Unlockable)
            {
                return false;
            }

            NRUnlockableDefinition unlockableDefinition = GraphDefinition.FindDefByHandle(handle);
            if (unlockableDefinition.ResourceCosts.Count() != 0)
            {
                foreach (NRResourceCost cost in unlockableDefinition.ResourceCosts)
                {
                    NRGameResourceManager.Instance.Add<double>(cost.Handle.Get(), -cost.Cost);
                }

                NRStatSystem statSystem = NRStatSystem.Instance;
                foreach (NRStatModifierPackage modifierPackage in unlockableDefinition.StatModifiers)
                {
                    modifierPackage.TryApply(statSystem);
                }
                
                NRNotificationSystem.NRNotificationSystem.ShowSimpleNotification(unlockableDefinition.Name);
            }
            
            UnlockedNodes.Add(handle);
            var links = GraphDefinition.FindLink(handle);
            if (links != null && links.To.NotNullOrEmpty())
            {
                OuterLayer.Add(handle);
            }

            var backLinks = GraphDefinition.FindLink(handle, true);
            CleanupOuterLayer(backLinks.To);
            
            OnNodeUnlocked.Invoke();
            return true;
        }

        public EUnlockableState GetUnlockableState(NRHandleRef handle)
        {
            if (UnlockedNodes.Contains(handle))
            {
                return EUnlockableState.Unlocked;
            }

            if (!GraphDefinition.ContainsNode(handle))
            {
                return EUnlockableState.None;
            }
            if (!HasUnlockedParent(handle))
            {
                return EUnlockableState.ParentLocked;
            }
            
            NRUnlockableDefinition unlockableDefinition = GraphDefinition.FindDefByHandle(handle);
            if (unlockableDefinition.ResourceCosts.Count() != 0)
            {
                foreach (NRResourceCost cost in unlockableDefinition.ResourceCosts)
                {
                    double resourceValue = NRGameResourceManager.Instance.Get<double>(cost.Handle.Get());
                    if (resourceValue < cost.Cost)
                    {
                        return EUnlockableState.PriceLocked;
                    }
                }
            }

            return EUnlockableState.Unlockable;
        }

        private void CleanupOuterLayer(List<NRHandleRef> entriesToCheck)
        {
            foreach (NRHandleRef parentHandle in entriesToCheck)
            {
                if (!OuterLayer.Contains(parentHandle))
                {
                    continue;
                }
                
                bool hasAnyLockedChildren = false;
                var links = GraphDefinition.FindLink(parentHandle);
                
                foreach (NRHandleRef child in links.To)
                {
                    if (!UnlockedNodes.Contains(child))
                    {
                        hasAnyLockedChildren = true;
                        break;
                    }
                }

                if (!hasAnyLockedChildren)
                {
                    OuterLayer.Remove(parentHandle);
                }
            }
        }

        private bool HasUnlockedParent(NRHandleRef handle)
        {
            var backLinks = GraphDefinition.FindLink(handle, true);
            if (backLinks == null || !backLinks.To.NotNullOrEmpty())
            {
                return false;
            }
            
            foreach (NRHandleRef link in backLinks.To)
            {
                if (UnlockedNodes.Contains(link))
                {
                    return true;
                }
            }

            return false;
        }
    }
}