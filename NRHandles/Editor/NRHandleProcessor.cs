#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;

namespace NerdingRoom.Scripts.Core.NRHandles.Editor
{
    [InitializeOnLoad]
    public static class NRHandleProcessor
    {
        static NRHandleProcessor()
        {
            EditorApplication.delayCall += Process;
        }

        static void Process()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }
            
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var asm in assemblies)
            {
                foreach (var type in asm.GetTypes())
                {
                    foreach (FieldInfo field in type.GetFields(
                                 BindingFlags.Static |
                                 BindingFlags.Public |
                                 BindingFlags.NonPublic))
                    {
                        if (!field.IsDefined(typeof(NRHandleAttribute)))
                            continue;

                        if (field.FieldType != typeof(NRHandle) && field.FieldType == typeof(NRHandleSO) &&
                            field.FieldType == typeof(NRHandleRef))
                        {
                            continue;
                        }
                        NRHandleAttribute attribute = field.GetCustomAttribute<NRHandleAttribute>();

                        NRHandleEditorSubsystem.RequestHandle(attribute.Name, attribute.Subfolder, OnCreated);
                        continue;

                        void OnCreated(NRHandleSO createdHandleSO)
                        {
                            if (field.FieldType == typeof(NRHandle))
                            {
                                field.SetValue(null, new NRHandle(createdHandleSO.Handle.Name));
                            }
                            if (field.FieldType == typeof(NRHandleSO))
                            {
                                field.SetValue(null, createdHandleSO);
                            }
                            if (field.FieldType == typeof(NRHandleRef))
                            {
                                field.SetValue(null, new NRHandleRef(createdHandleSO));
                            }
                        }
                    }
                }
            }
        }
    }
}
#endif