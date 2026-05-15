using System;
using System.Collections.Generic;
using NerdingRoom.Scripts.Core.NRHandles;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.NRUnlockables
{
    
    public class NRUnlockablesGraphDefinition : ScriptableObject
    {
        [Serializable]
        public class NRGraphLink
        {
            public NRHandleRef From;    
            public List<NRHandleRef> To;
        }
        
        public NRHandleRef RootNodeHandle;
        public List<NRGraphLink> LinkedEntries = new();
        public List<NRGraphLink> BackLinkedEntries = new();
        public List<NRUnlockableDefinition> Definitions = new();

        public NRGraphLink FindOrAddLink(NRHandleRef handleRef, bool backLink = false)
        {
            List<NRGraphLink> links = backLink ? BackLinkedEntries : LinkedEntries;
            foreach (NRGraphLink link in links)
            {
                if (link.From.Equals(handleRef))
                {
                    return link;
                }
            }

            NRGraphLink newLink = new NRGraphLink()
            {
                From = handleRef,
                To = new()
            };
            links.Add(newLink);
            
            return newLink;
        }

        public NRGraphLink FindLink(NRHandleRef handleRef, bool backLink = false)
        {
            List<NRGraphLink> links = backLink ? BackLinkedEntries : LinkedEntries;
            foreach (NRGraphLink link in links)
            {
                if (link.From.Equals(handleRef))
                {
                    return link;
                }
            }

            return null;
        }

        public bool ContainsNode(NRHandleRef handleRef)
        {
            if (RootNodeHandle.Equals(handleRef))
            {
                return true;
            }

            foreach (NRUnlockableDefinition node in Definitions)
            {
                if (node.DefinitionHandle.Equals(handleRef))
                {
                    return true;
                }
            }

            return false;
        }

        public NRUnlockableDefinition FindDefByHandle(NRHandleRef handleRef)
        {
            foreach (NRUnlockableDefinition node in Definitions)
            {
                if (node.DefinitionHandle.Equals(handleRef))
                {
                    return node;
                }
            }

            return null;
        }
    }
    
}