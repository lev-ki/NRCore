#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRUnlockables;
using NerdingRoom.Scripts.Core.Utility;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.Unlockables.Editor
{
    [ScriptedImporter(1, NRUnlockablesGraph.AssetExtension)]
    internal class NRUnlockablesGraphImporter : ScriptedImporter
    {
        private const string OutputDefinitionAssetIdName = "OutputDefinition";

        private NRUnlockablesGraphDefinition outputDefinition { get; set; }

        public override void OnImportAsset(AssetImportContext ctx)
        {
            var graph = GraphDatabase.LoadGraphForImporter<NRUnlockablesGraph>(ctx.assetPath);
            if (graph == null)
            {
                Debug.LogError($"Failed to load unlockables graph object: {ctx.assetPath}");
                return;
            }

            CompileGraph(graph);

            if (outputDefinition != null)
            {
                ctx.AddObjectToAsset(OutputDefinitionAssetIdName, outputDefinition);
                ctx.SetMainObject(outputDefinition);
                NRUnlockablesEditorSubsystem.RequestCleanup(outputDefinition, graph.Name);
            }
        }

        private void CompileGraph(NRUnlockablesGraph graph)
        {
            outputDefinition = ScriptableObject.CreateInstance<NRUnlockablesGraphDefinition>();
            
            IEnumerable<INode> nodes = graph.GetNodes();
            NRUnlockableRootNode rootNode = nodes.OfType<NRUnlockableRootNode>().FirstOrDefault();
            if (rootNode == null)
            {
                return;
            }

            outputDefinition.RootNodeHandle = new NRHandleRef(NRHandleSO.TryGetHandle(graph.Name + "_" + rootNode.cachedHandleName, "Unlockables"));
            if (!outputDefinition.RootNodeHandle.IsValid())
            {
                return;
            }

            IPort currentPort = rootNode.GetOutputPortByName("Unlockable Handle");

            TraverseGraph(graph, outputDefinition.RootNodeHandle, currentPort);
        }

        private void TraverseGraph(NRUnlockablesGraph graph, NRHandleRef sourceHandle, IPort currentPort)
        {
            List<IPort> connectedPorts = new List<IPort>();
            currentPort.GetConnectedPorts(connectedPorts);

            NRUnlockablesGraphDefinition.NRGraphLink forwardLinks = outputDefinition.FindOrAddLink(sourceHandle);

            foreach (IPort port in connectedPorts)
            {
                NRUnlockableNode node = port.GetNode() as NRUnlockableNode;
                if (node == null)
                {
                    continue;
                }

                NRHandleSO handle = NRHandleSO.TryGetHandle(graph.Name + "_" + node.cachedHandleName, "Unlockables");

                if (!handle)
                {
                    continue;
                }

                NRHandleRef handleRef = new NRHandleRef(handle);
                
                NRUnlockableDefinition def = NRUnlockablesEditorSubsystem.TryGetDef(handle);

                if (def != null)
                {
                    if (!outputDefinition.Definitions.Contains(def))
                    {
                        outputDefinition.Definitions.Add(def);
                    }
                }
                
                if (!forwardLinks.To.Contains(handleRef)) forwardLinks.To.Add(handleRef);
                
                NRUnlockablesGraphDefinition.NRGraphLink backLinks = outputDefinition.FindOrAddLink(handleRef, true);
                if (!backLinks.To.Contains(sourceHandle)) backLinks.To.Add(sourceHandle);

                IPort nextPort = node.GetOutputPortByName("Unlockable Handle");
                
                TraverseGraph(graph, handleRef, nextPort);
            }
        }
    }
}
#endif
