using System;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "Config/Core Settings")]
public class NRCoreSettings : ScriptableObject
{
    public string HandlesRoot = "Assets/Resources/Handles";
    public string HandlesResourcePath
    {
        get
        {
            const string marker = "/Resources/";
            string folder = (HandlesRoot ?? "").Replace('\\', '/').TrimEnd('/');
            int start = folder.LastIndexOf(marker, StringComparison.Ordinal);
            return start < 0 ? folder : folder.Substring(start + marker.Length);
        }
    }
    public string UnlockablesRoot = "Assets/Resources/Unlockables";
}

#if UNITY_EDITOR
static class NRCoreSettingsProvider
{
    [SettingsProvider]
    public static SettingsProvider Create()
    {
        var provider = new SettingsProvider("Project/Dev Settings", SettingsScope.Project)
        {
            guiHandler = (searchContext) =>
            {
                NRCoreSettings settings = NRCoreSettingsLoader.Get();
                Editor.CreateEditor(settings).OnInspectorGUI();
            }
        };

        return provider;
    }
}
#endif

public static class NRCoreSettingsLoader
{
    private static NRCoreSettings instance;

    public static NRCoreSettings Get()
    {
        if (!instance)
        {
            instance = Resources.Load<NRCoreSettings>("NRCoreSettings");
#if UNITY_EDITOR
            if (!instance)
            {
                if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                {
                    AssetDatabase.CreateFolder("Assets", "Resources");
                }
                instance = ScriptableObject.CreateInstance<NRCoreSettings>();

                EnsureFolder(instance.HandlesRoot);
                EnsureFolder(instance.UnlockablesRoot);
                
                AssetDatabase.CreateAsset(instance, "Assets/Resources/NRCoreSettings.asset");
                AssetDatabase.SaveAssets();
            }

            void EnsureFolder(string path)
            {
                if (string.IsNullOrEmpty(path)) return;
                
                string[] folders = path.Split('/');
                string currentPath = folders[0];
                for (int i = 1; i < folders.Length; i++)
                {
                    string nextPath = currentPath + "/" + folders[i];
                    if (!AssetDatabase.IsValidFolder(nextPath))
                    {
                        AssetDatabase.CreateFolder(currentPath, folders[i]);
                    }
                    currentPath = nextPath;
                }
            }
#endif
        }
        return instance;
    }
}