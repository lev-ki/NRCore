#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.Utility.Editor
{
    public class NRAssetsFinder
    {
        public static List<T> FindAssets<T>(params string[] paths) where T : Object
        {
            string[] assetGUIDs = AssetDatabase.FindAssets("t:" + typeof(T), paths);
            List<T> assets = new List<T>();
            foreach (string guid in assetGUIDs)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
                assets.Add(asset);
            }
            return assets;
        }       
    }
}
#endif
