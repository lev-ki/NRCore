#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(NRCoreSettings))]
public class NRCoreSettingsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var settings = (NRCoreSettings)target;

        if (GUILayout.Button("Select Handles Folder"))
        {
            string path = EditorUtility.OpenFolderPanel(
                "Select Handles Folder",
                "Assets",
                "Assets/Resources"
            );

            if (!string.IsNullOrEmpty(path))
            {
                if (path.StartsWith(Application.dataPath))
                {
                    path = "Assets" + path.Substring(Application.dataPath.Length);
                }
                settings.HandlesRoot = path;
                EditorUtility.SetDirty(settings);
            }
        }
        if (GUILayout.Button("Select Unlockables Folder"))
        {
            string path = EditorUtility.OpenFolderPanel(
                "Select Unlockables Folder",
                "Assets",
                "Assets/Resources"
            );

            if (!string.IsNullOrEmpty(path))
            {
                if (path.StartsWith(Application.dataPath))
                {
                    path = "Assets" + path.Substring(Application.dataPath.Length);
                }
                settings.UnlockablesRoot = path + '/';
                EditorUtility.SetDirty(settings);
            }
        }
    }
}
#endif