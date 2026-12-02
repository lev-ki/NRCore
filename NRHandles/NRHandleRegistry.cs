using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.NRHandles
{
    public static class NRHandleRegistry
    {
        static NRHandleRegistry()
        {
#if UNITY_EDITOR
            EditorApplication.projectChanged += LoadHandles;
#endif
            LoadHandles();
        }
        static Dictionary<string, NRHandleSO> _all;

        public static IReadOnlyDictionary<string, NRHandleSO> All
        {
            get
            {
                if (_all == null)
                    LoadHandles();

                return _all;
            }
        }

        static void LoadHandles()
        {
#if UNITY_EDITOR
            var assets = UnityEditor.AssetDatabase.FindAssets("t:NRHandleSO");
#else
            NRCoreSettings settings = NRCoreSettingsLoader.Get();
            if (!settings)
            {
                return;
            }
            string baseHandlesPath = settings.HandlesRoot;
            
            if (String.IsNullOrEmpty(baseHandlesPath))
            {
                return;
            }
            var assets = Resources.LoadAll<NRHandleSO>(settings.HandlesResourcePath);
#endif
            
            _all = new();

            foreach (var a in assets)
            {
#if UNITY_EDITOR
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(a);
                NRHandleSO so = UnityEditor.AssetDatabase.LoadAssetAtPath<NRHandleSO>(path);
#else
                NRHandleSO so = a;
#endif
                _all[so.Handle.Name] = so;
            }
        }
    }
}