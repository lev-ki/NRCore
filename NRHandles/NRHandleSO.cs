using System;
using MyBox;
using UnityEditor;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.NRHandles
{
    [CreateAssetMenu(fileName = "Handle", menuName = "ScriptableObjects/NRHandle", order = 1)]
    public class NRHandleSO : ScriptableObject, IEquatable<NRHandleSO>
    {
        [SerializeField]
        private NRHandle handle;
        
        public NRHandle Handle => handle;

        public static NRHandleSO TryGetHandle(string name, string subfolder = "")
        {
            if (string.IsNullOrEmpty(name))
            {
                return null;
            }

            NRCoreSettings settings = NRCoreSettingsLoader.Get();
            if (!settings)
            {
                return null;
            }
            string baseHandlesPath = settings.HandlesRoot;
            
            if (String.IsNullOrEmpty(baseHandlesPath))
            {
                return null;
            }
            if (baseHandlesPath.EndsWith('/'))
            {
                baseHandlesPath = baseHandlesPath.Substring(0, baseHandlesPath.Length - 1);
            }
            string path = baseHandlesPath + '/';

            if (!string.IsNullOrEmpty(subfolder))
                path += subfolder + "/";

            path += name + ".asset";

#if UNITY_EDITOR
            var handle = AssetDatabase.LoadAssetAtPath<NRHandleSO>(path);
            if (handle && handle.Handle.IsValid())
            {
                return handle;
            }
#endif
            string folder = settings.HandlesResourcePath;
            if (!string.IsNullOrEmpty(subfolder)) folder += "/" + subfolder;
            return Resources.Load<NRHandleSO>(folder + "/" + name);
        }

        public static NRHandleSO GetOrCreate(string name, string subfolder = "")
        {
            if (string.IsNullOrEmpty(name))
                return null;

#if UNITY_EDITOR
            NRCoreSettings settings = NRCoreSettingsLoader.Get();
            if (!settings)
            {
                return null;
            }
            string baseHandlesPath = settings.HandlesRoot;
            
            if (String.IsNullOrEmpty(baseHandlesPath))
            {
                return null;
            }

            if (baseHandlesPath.EndsWith('/'))
            {
                baseHandlesPath = baseHandlesPath.Substring(0, baseHandlesPath.Length - 1);
            }

            if (!AssetDatabase.IsValidFolder(baseHandlesPath))
            {
                Debug.LogError("Folder does not exist! " + baseHandlesPath);
                return null;
            }
            
            string assetPath = baseHandlesPath + '/';

            if (!string.IsNullOrEmpty(subfolder))
            {
                AssetDatabase.GetSubFolders(baseHandlesPath);
                assetPath += subfolder;
                if (!AssetDatabase.IsValidFolder(assetPath))
                {
                    string guid = AssetDatabase.CreateFolder(baseHandlesPath, subfolder);
                    if (string.IsNullOrEmpty(guid))
                    {
                        Debug.LogError("Failed to create subfolder! " + assetPath);
                        return null;
                    }
                }
            }
            
            assetPath += '/' + name + ".asset";

            var handle = AssetDatabase.LoadAssetAtPath<NRHandleSO>(assetPath);

            if (handle != null)
            {
                return handle;
            }

            handle = ScriptableObject.CreateInstance<NRHandleSO>();
            handle.handle = new NRHandle(name);

            AssetDatabase.CreateAsset(handle, assetPath);
            AssetDatabase.SaveAssets();

            return handle;
#else
            return TryGetHandle(name, subfolder);
#endif
        }
        
        public bool Equals(NRHandleSO other)
        {
            return other && handle == other.Handle;
        }
        
        public bool Equals(string other)
        {
            return !other.IsNullOrEmpty() && handle.Name == other;
        }

        public bool Equals(NRHandle other)
        {
            return Equals(other.Name);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (obj is NRHandle other)
            {
                return handle.Equals(other);
            }
            if (obj is NRHandleSO otherHandleSO)
            {
                return handle.Equals(otherHandleSO.Handle);
            }

            if (obj is NRHandleRef otherRef)
            {
                return handle.Equals(otherRef.Get());
            }
            
            return false;
        }

        public override int GetHashCode()
        {
            return handle.GetHashCode();
        }
    }
}