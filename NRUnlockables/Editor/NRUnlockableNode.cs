#if UNITY_EDITOR
using System;
using NerdingRoom.Scripts.Core.NRGameResources.Editor;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRHandles.Editor;
using NerdingRoom.Scripts.Core.NRStats;
using NerdingRoom.Scripts.Core.NRStats.Editor;
using NerdingRoom.Scripts.Core.NRUnlockables;
using NerdingRoom.Scripts.Core.Utility;
using Unity.GraphToolkit.Editor;
using UnityEngine.Localization;

namespace NerdingRoom.Scripts.Core.Unlockables.Editor
{
    [Serializable]
    public class NRUnlockableNode : Node
    {
        public string graphPrefix = "";
        public string cachedHandleName = "";

        [NRHandle("_________________________________________________________________", "Utility")]
        public NRHandleSO SpacerHandle;
        
        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            SpacerHandle = NRHandleSO.GetOrCreate("_________________________________________________________________", "Utility");
            context.AddOption<string>("handleName")
                .WithDisplayName("Handle")
                .Delayed();

            context.AddOption<int>("extraParents")
                .WithDefaultValue(0)
                .WithDisplayName("Number of extra parent nodes")
                .Delayed();

            context.AddOption<int>("resNum")
                .WithDefaultValue(1)
                .WithDisplayName("Number of required resources")
                .Delayed();

            context.AddOption<int>("statsNum")
                .WithDefaultValue(1)
                .WithDisplayName("Number of stats")
                .Delayed();
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            INodeOption handleNameOpt = GetNodeOptionByName("handleName");
            handleNameOpt.TryGetValue(out string handleName);

            NRUnlockableDefinition def = null;
            if (!string.IsNullOrEmpty(handleName))
            {
                cachedHandleName = handleName;
                if (graphPrefix != "")
                {
                    NRHandleSO handle = NRHandleSO.TryGetHandle(graphPrefix + "_" + cachedHandleName, "Unlockables");
                    if (handle && handle.Handle.IsValid())
                    {
                        def = NRUnlockablesEditorSubsystem.TryGetDef(handle);
                    }
                }
            }

            INodeOption extraParentNumOpt = GetNodeOptionByName("extraParents");
            extraParentNumOpt.TryGetValue(out int extraParentNum);

            INodeOption resNumOpt = GetNodeOptionByName("resNum");
            resNumOpt.TryGetValue(out int resNum);

            INodeOption statsNumOpt = GetNodeOptionByName("statsNum");
            statsNumOpt.TryGetValue(out int statsNum);

            context.AddInputPort<NRHandleSO>("SpacerHandle").WithDefaultValue(SpacerHandle).Build();
            
            context.AddInputPort<NRHandleSO>($"Parent Unlockable Handle").Build();

            for (int i = 0; i < extraParentNum; ++i)
            {
                context.AddInputPort<NRHandleSO>($"Parent Unlockable Handle {i + 1}").Build();
            }

            context.AddInputPort<LocalizedString>($"Unlockable Name").Build();
            context.AddInputPort<LocalizedString>($"Unlockable Description").Build();
            context.AddInputPort<LocalizedString>($"Unlock Message").Build();

            for (int i = 0; i < resNum; ++i)
            {
                if (def && def.ResourceCosts.Count >= i)
                {
                    NRResourceHandleWrapper wrapper = new NRResourceHandleWrapper(def.ResourceCosts[i].Handle.handleSO);
                    context.AddInputPort<NRResourceHandleWrapper>($"Resource {i} handle").WithDefaultValue(wrapper).Build();
                    context.AddInputPort<double>($"Resource {i} cost").WithDefaultValue(def.ResourceCosts[i].Cost).Build();
                }
                else
                {
                    context.AddInputPort<NRResourceHandleWrapper>($"Resource {i} handle").Build();
                    context.AddInputPort<double>($"Resource {i} cost").Build();
                }
            }

            for (int i = 0; i < statsNum; ++i)
            {
                if (def && def.StatModifiers.Count >= i)
                {
                    NRStatHandleWrapper wrapper = new NRStatHandleWrapper(def.StatModifiers[i].TargetStat.handleSO);
                    context.AddInputPort<NRStatHandleWrapper>($"Stat {i} - handle").WithDefaultValue(wrapper).Build();
                    context.AddInputPort<string>($"Stat {i} - Modifier Name").WithDefaultValue(def.StatModifiers[i].Modifier.Name).Build();
                    context.AddInputPort<NRModifier.ModifierType>($"Stat {i} - Modifier Type").WithDefaultValue(def.StatModifiers[i].Modifier.Type).Build();
                    context.AddInputPort<double>($"Stat {i} - Modifier Value").WithDefaultValue(def.StatModifiers[i].Modifier.Value).Build();
                }
                else
                {
                    context.AddInputPort<NRStatHandleWrapper>($"Stat {i} - handle").Build();
                    context.AddInputPort<string>($"Stat {i} - Modifier Name").Build();
                    context.AddInputPort<NRModifier.ModifierType>($"Stat {i} - Modifier Type").Build();
                    context.AddInputPort<double>($"Stat {i} - Modifier Value").Build();
                }
            }

            context.AddOutputPort<NRHandleSO>("Unlockable Handle").Build();
        }
    }
}
#endif
