#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace NerdingRoom.Scripts.Core.NRGameResources.Editor
{
    [CustomPropertyDrawer(typeof(NRResourceHandleWrapper), true)]
    public class NRResourceHandleWrapperDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty newProperty = property.FindPropertyRelative("Handle");
            return new PropertyField(newProperty);
        }
    }
}
#endif
