#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace NerdingRoom.Scripts.Core.NRStats.Editor
{
    [CustomPropertyDrawer(typeof(NRStatHandleWrapper), true)]
    public class NRStatHandleWrapperDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty newProperty = property.FindPropertyRelative("Handle");
            return new PropertyField(newProperty);
        }
    }
}
#endif
