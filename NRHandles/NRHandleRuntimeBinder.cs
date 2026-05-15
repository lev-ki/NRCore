using System;
using System.Reflection;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.NRHandles
{
    public static class NRHandleRuntimeBinder
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void BindAll()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var asm in assemblies)
            {
                foreach (var type in asm.GetTypes())
                {
                    foreach (var field in type.GetFields(
                                 BindingFlags.Static |
                                 BindingFlags.Public |
                                 BindingFlags.NonPublic))
                    {
                        NRHandleAttribute attribute = field.GetCustomAttribute<NRHandleAttribute>();
                        if (attribute == null)
                        {
                            continue;
                        }
                        
                        NRHandleSO handleSO = NRHandleSO.TryGetHandle(attribute.Name, attribute.Subfolder);

                        if (handleSO == null)
                        {
                            Debug.LogError($"Missing handle: {attribute.Subfolder}/{attribute.Name}");
                            continue;
                        }

                        if (field.FieldType == typeof(NRHandle))
                        {
                            field.SetValue(null, new NRHandle(handleSO.Handle.Name));
                        }
                        if (field.FieldType == typeof(NRHandleSO))
                        {
                            field.SetValue(null, handleSO);
                        }
                        if (field.FieldType == typeof(NRHandleRef))
                        {
                            field.SetValue(null, new NRHandleRef(handleSO));
                        }
                    }
                }
            }
        }
    }
}