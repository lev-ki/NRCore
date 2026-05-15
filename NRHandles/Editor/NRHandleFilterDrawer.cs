#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Linq;
using MyBox.EditorTools;
using NerdingRoom.Scripts.Core.NRHandles;

namespace NerdingRoom.Scripts.Core.NRHandles.Editor
{
    [CustomPropertyDrawer(typeof(NRHandleFilterAttribute))]
    public class NRHandleFilterDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            NRHandleFilterAttribute attr = (NRHandleFilterAttribute) attribute;

            IReadOnlyDictionary<string, NRHandleSO> all = NRHandleRegistry.All;

            List<string> filtered = all.Keys
                .Where(k => Matches(k, attr.Pattern))
                .OrderBy(k => k)
                .ToList();
            
            filtered.Insert(0, "None");
            
            List<string> displayedOptions = new List<string>();
            foreach (string str in filtered)
            {
                if (str == "None")
                {
                    displayedOptions.Add("None");
                    continue;
                }
                displayedOptions.Add(str.Substring(str.IndexOf(attr.Pattern + ".") + attr.Pattern.Length + 1));
            }
            
            if (filtered.Count == 0)
            {
                EditorGUI.LabelField(
                    position,
                    label.text,
                    "No matching handles");

                return;
            }

            string current = "";
            object currentValue = property.GetValue();

            if (currentValue != null)
            {
                if (currentValue is NRHandle currentHandle)
                {
                    current = currentHandle.Name;
                }
                else if (currentValue is NRHandleSO currentHandleSO)
                {
                    current = currentHandleSO.Handle.Name;
                }
                else if (currentValue is NRHandleRef currentHandleRef)
                {
                    current = currentHandleRef.Get().Name;
                }
            }

            int index = Mathf.Max(0, filtered.IndexOf(current));
            
            int newIndex = EditorGUI.Popup(
                position,
                label.text,
                index,
                displayedOptions.ToArray());

            if (newIndex != index)
            {
                string path = filtered[newIndex];
                NRHandleSO handle = all[path];
                Type type = fieldInfo.FieldType;
                if (type == typeof(NRHandle))
                {
                    property.FindPropertyRelative("Name").stringValue = handle.Handle.Name;
                }
                else if (type == typeof(NRHandleSO))
                {
                    property.objectReferenceValue = handle;
                }
                else if (type == typeof(NRHandleRef))
                {
                    property.FindPropertyRelative("handleSO").objectReferenceValue = handle;
                }
            }
        }

        bool Matches(string path, string pattern)
        {
            if (pattern.EndsWith(".*"))
            {
                var prefix = pattern[..^2];
                return path.StartsWith(prefix + ".");
            }

            return path.StartsWith(pattern);
        }
    }
}
#endif