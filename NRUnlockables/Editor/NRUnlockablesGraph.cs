#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRHandles.Editor;
using Unity.GraphToolkit.Editor;
using UnityEditor;

namespace NerdingRoom.Scripts.Core.Unlockables.Editor
{
    [Graph(AssetExtension)]
    [Serializable]
    public class NRUnlockablesGraph : Graph
    {
        public const string AssetExtension = "nrug";

        [MenuItem("Assets/Create/Unlockables/Graph", false)]
        static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<NRUnlockablesGraph>();
        }

        public override void OnEnable()
        {
            NRUnlockablesEditorSubsystem.CurrentlyEditedGraphName = Name;
            IEnumerable<INode> nodes = GetNodes();
            foreach (INode node in nodes)
            {
                if (node is NRUnlockableNode nodeUnlockable)
                {
                    nodeUnlockable.graphPrefix = Name;
                }
            }
        }

        public override void OnGraphChanged(GraphLogger graphLogger)
        {
            RequestAll();
        }

        public void RequestAll()
        {
            IEnumerable<INode> nodes = GetNodes();
            foreach (INode node in nodes)
            {
                NRUnlockableRootNode rootNode = node as NRUnlockableRootNode;
                if (rootNode != null)
                {
                    string handleName = Name + "_" + rootNode.cachedHandleName;
                    NRHandleEditorSubsystem.RequestHandle(handleName, "Unlockables");
                    continue;
                }
                
                NRUnlockableNode nodeUnlockable = node as NRUnlockableNode;
                
                if (nodeUnlockable != null)
                {
                    string handleName = Name + "_" + nodeUnlockable.cachedHandleName;
                    NRHandleEditorSubsystem.RequestHandle(handleName, "Unlockables");
                    NRUnlockablesEditorSubsystem.RequestDefinition(new NRHandle(handleName), nodeUnlockable);
                }
            }
        }
    }
}
#endif
