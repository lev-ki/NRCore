using System.Collections.Generic;
using NerdingRoom.Scripts.Core.NRGameResources;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRStats;
using UnityEngine;
using UnityEngine.Localization;

namespace NerdingRoom.Scripts.Core.NRUnlockables
{
    [CreateAssetMenu(fileName = "Unlockable", menuName = "Unlockables/Definition", order = 1)]
    public class NRUnlockableDefinition : ScriptableObject
    {
		public NRHandleRef DefinitionHandle;

        public LocalizedString Name;

        public List<NRResourceCost> ResourceCosts;
        
        public List<NRStatModifierPackage> StatModifiers;
        
        [SerializeField, HideInInspector]
        private string ContentHash;
        
    }
}