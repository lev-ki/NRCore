#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using NerdingRoom.Scripts.Core.NRGameResources;
using NerdingRoom.Scripts.Core.NRGameResources.Editor;
using NerdingRoom.Scripts.Core.NRHandles;
using NerdingRoom.Scripts.Core.NRStats;
using NerdingRoom.Scripts.Core.NRStats.Editor;
using NerdingRoom.Scripts.Core.NRUnlockables;
using NerdingRoom.Scripts.Core.Utility.Editor;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace NerdingRoom.Scripts.Core.Unlockables.Editor
{
    [InitializeOnLoad]
    public static class NRUnlockablesEditorSubsystem
    {
        public class Request
        {
            public virtual bool TryProcess()
            {
                return false;
            }
        }

        public class UnlockableDefRequest : Request
        {
            public NRHandle Handle;
            public NRUnlockableNode Node;

            public UnlockableDefRequest(NRHandle handle, NRUnlockableNode node)
            {
                Handle = handle;
                Node = node;
            }

            public override bool TryProcess()
            {
                NRHandleSO handle = NRHandleSO.TryGetHandle(Handle.Name, "Unlockables");
                if (handle == null)
                {
                    return false;
                }

                NRUnlockableDefinition def = GetOrCreateDefinition(handle, Node);

                return def != null;
            }
        }

        public class CleanupRequest : Request
        {
            private string GraphName;

            public Dictionary<NRHandleRef, NRUnlockableDefinition> Nodes;
            public List<NRUnlockableDefinition> Definitions;
            public NRHandleRef RootHandle;

            public CleanupRequest(NRUnlockablesGraphDefinition graphDef, string graphName)
            {
                Nodes = new();
                foreach (NRUnlockableDefinition def in graphDef.Definitions)
                {
                    Nodes.Add(def.DefinitionHandle, def);
                }
                Definitions = graphDef.Definitions;
                GraphName = graphName;
                RootHandle = graphDef.RootNodeHandle;
            }

            public override bool TryProcess()
            {
                NRCoreSettings settings = NRCoreSettingsLoader.Get();
                if (!settings)
                {
                    return false;
                }
                string baseUnlockablesPath = settings.UnlockablesRoot;
                string baseHandlesPath = settings.HandlesRoot;
                
                if (String.IsNullOrEmpty(baseUnlockablesPath) || String.IsNullOrEmpty(baseHandlesPath))
                {
                    return false;
                }

                if (baseHandlesPath.EndsWith('/'))
                {
                    baseHandlesPath = baseHandlesPath.Substring(0, baseHandlesPath.Length - 1);
                }

                if (baseUnlockablesPath.EndsWith('/'))
                {
                    baseUnlockablesPath =  baseUnlockablesPath.Substring(0, baseUnlockablesPath.Length - 1);
                }
                
                List<NRHandleSO> handles = NRAssetsFinder.FindAssets<NRHandleSO>(baseHandlesPath);
                string stringToSearchFor = $"{GraphName}_";
                foreach (NRHandleSO handle in handles)
                {
                    if (handle.Equals(RootHandle))
                    {
                        continue;
                    }

                    if (handle.name.StartsWith(stringToSearchFor) && !Nodes.ContainsKey(new NRHandleRef(handle)))
                    {
                        AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(handle));
                    }
                }

                List<NRUnlockableDefinition> defs =
                    NRAssetsFinder.FindAssets<NRUnlockableDefinition>(baseUnlockablesPath);
                stringToSearchFor = $"UNL_{GraphName}_";
                foreach (NRUnlockableDefinition def in defs)
                {
                    if (def.name.StartsWith(stringToSearchFor) && !Definitions.Contains(def))
                    {
                        AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(def));
                    }
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                return true;
            }
        }

        public static string CurrentlyEditedGraphName = null;

        private static readonly Queue<Request> _queue = new();

        static NRUnlockablesEditorSubsystem()
        {
            EditorApplication.update += ProcessQueue;
        }

        public static void RequestCleanup(NRUnlockablesGraphDefinition graphDef, string graphName)
        {
            _queue.Enqueue(new CleanupRequest(graphDef, graphName));
        }

        public static void RequestDefinition(NRHandle handle, NRUnlockableNode node)
        {
            if (!handle.IsValid() || node == null)
            {
                return;
            }
            
            _queue.Enqueue(new UnlockableDefRequest(handle, node));
        }

        
        private static void PopulateFromNode(NRUnlockableDefinition unlockable, NRHandleSO handle, NRUnlockableNode sourceNode)
        {
            unlockable.DefinitionHandle = new NRHandleRef(handle);
            unlockable.ResourceCosts = new();
            INodeOption resNumOpt = sourceNode.GetNodeOptionByName("resNum");
            resNumOpt.TryGetValue(out int resNum);
            INodeOption statsNumOpt = sourceNode.GetNodeOptionByName("statsNum");
            statsNumOpt.TryGetValue(out int statsNum);

            IPort unlockableNamePort = sourceNode.GetInputPortByName($"Unlockable Name");
            unlockableNamePort?.TryGetValue(out unlockable.Name);

            if (resNum > 0)
            {
                for (int i = 0; i < resNum; ++i)
                {
                    NRResourceHandleWrapper resHandleSOWrapper = null;
                    double resCost = 0;
                    
                    IPort resHandlePort = sourceNode.GetInputPortByName($"Resource {i} handle");
                    resHandlePort?.TryGetValue(out resHandleSOWrapper);
                    IPort resCostPort = sourceNode.GetInputPortByName($"Resource {i} cost");
                    resCostPort?.TryGetValue(out resCost);
                    if (resHandleSOWrapper != null)
                    {
                        unlockable.ResourceCosts.Add(new NRResourceCost()
                        {
                            Handle = new NRHandleRef(resHandleSOWrapper.Handle),
                            Cost = resCost
                        });

                        string NameCostKey = $"count-{i}";

                        if (unlockable.Name.ContainsKey(NameCostKey) &&
                            unlockable.Name[NameCostKey] is DoubleVariable variable)
                        {
                            variable.Value = resCost;
                        }
                        
                        // string NameResNameKey = $"resName-{i}";
                        // if (unlockable.Name.ContainsKey(NameCostKey))
                        // {
                        //     var variable = unlockable.Name["NameCostKey"] as StringVariable;
                        //     if (variable != null) variable.Value = ;
                        // }
                    }
                }
            }

            List<NRStatModifierPackage> packages = new List<NRStatModifierPackage>();
            for (int i = 0; i < statsNum; ++i)
            {
                NRStatHandleWrapper statHandleSOWrapper = null;
                string modName = null;
                NRModifier.ModifierType modType = default;
                double modValue = 0;

                IPort statHandlePort = sourceNode.GetInputPortByName($"Stat {i} - handle");
                statHandlePort?.TryGetValue(out statHandleSOWrapper);
                IPort modNamePort = sourceNode.GetInputPortByName($"Stat {i} - Modifier Name");
                modNamePort?.TryGetValue(out modName);
                IPort modTypePort = sourceNode.GetInputPortByName($"Stat {i} - Modifier Type");
                modTypePort?.TryGetValue(out modType);
                IPort modValuePort = sourceNode.GetInputPortByName($"Stat {i} - Modifier Value");
                modValuePort?.TryGetValue(out modValue);

                if (statHandleSOWrapper != null)
                {
                    NRStatModifierPackage package = new NRStatModifierPackage
                    {
                        TargetStat = new NRHandleRef(statHandleSOWrapper.Handle),
                        Modifier = new NRModifier(modName ?? "default", modType, modValue)
                    };
                    packages.Add(package);
                }
            }
            unlockable.StatModifiers = packages;
        }
        
        public static NRUnlockableDefinition TryGetDef(string handleName)
        {
            if (string.IsNullOrEmpty(handleName))
            {
                return null;
            }
            NRCoreSettings settings = NRCoreSettingsLoader.Get();
            if (!settings)
            {
                return null;
            }
            string baseUnlockablesPath = settings.UnlockablesRoot;
            
            if (baseUnlockablesPath.EndsWith('/'))
            {
                baseUnlockablesPath =  baseUnlockablesPath.Substring(0, baseUnlockablesPath.Length - 1);
            }
            string assetPath = baseUnlockablesPath + "/UNL_" + handleName + ".asset";
            return (NRUnlockableDefinition)AssetDatabase.LoadAssetAtPath(assetPath, typeof(NRUnlockableDefinition));
        }
        
        public static NRUnlockableDefinition TryGetDef(NRHandleSO handle)
        {
            if (!handle)
            {
                return null;
            }
            return TryGetDef(handle.Handle.Name);
        }
        
        public static NRUnlockableDefinition GetOrCreateDefinition(NRHandleSO handle, NRUnlockableNode sourceNode)
        {
            if (!handle || sourceNode == null)
            {
                return null;
            }
            NRCoreSettings settings = NRCoreSettingsLoader.Get();
            if (!settings)
            {
                return null;
            }
            string baseUnlockablesPath = settings.UnlockablesRoot;

            if (baseUnlockablesPath.EndsWith('/'))
            {
                baseUnlockablesPath =  baseUnlockablesPath.Substring(0, baseUnlockablesPath.Length - 1);
            }
            string assetPath = baseUnlockablesPath + "/UNL_" + handle.Handle.Name + ".asset";
            
            NRUnlockableDefinition unlockable = (NRUnlockableDefinition) AssetDatabase.LoadAssetAtPath(assetPath, typeof(NRUnlockableDefinition));

            // string newHash = ComputeContentHash(handle, sourceNode);
            
            if (unlockable)
            {
                // if (unlockable.ContentHash == newHash)
                // {
                //     AssetDatabase.Refresh();
                //     return unlockable;
                // }
                // Update existing asset in place
                PopulateFromNode(unlockable, handle, sourceNode);
                // unlockable.ContentHash = newHash;
                EditorUtility.SetDirty(unlockable);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                return unlockable;
            }
            // Create new asset
            unlockable = ScriptableObject.CreateInstance<NRUnlockableDefinition>();
            PopulateFromNode(unlockable, handle, sourceNode);
            // unlockable.ContentHash = newHash;
            AssetDatabase.CreateAsset(unlockable, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return unlockable;
        }
        
        private static void ProcessQueue()
        {
            if (_queue.Count == 0)
                return;

            for (int i = 0; i < 10; ++i)
            {
                Request req = _queue.Dequeue();

                if (!req.TryProcess())
                {
                    _queue.Enqueue(req);
                }

                if (_queue.Count == 0)
                    return;
            }
        }
    }
}
#endif
