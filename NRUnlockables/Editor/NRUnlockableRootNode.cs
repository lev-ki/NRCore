#if UNITY_EDITOR
using System;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.Utility;
using Unity.GraphToolkit.Editor;

namespace NerdingRoom.Scripts.Core.Unlockables.Editor
{
    [Serializable]
    public class NRUnlockableRootNode : Node
    {
        public string cachedHandleName = "";
        
        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<string>("handleName")
                .WithDisplayName("Handle")
                .Delayed();
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            INodeOption handleNameOpt = GetNodeOptionByName("handleName");
            handleNameOpt.TryGetValue(out string handleName);
            
            if (!string.IsNullOrEmpty(handleName))
            {
                cachedHandleName = handleName;
                // NRHandleSubsystem.RequestHandle(cachedHandleName, "Unlockables");
            }

            context.AddOutputPort<NRHandleSO>($"Unlockable Handle").Build();
        }
    }
}
#endif