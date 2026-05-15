using UnityEngine;

namespace NerdingRoom.Scripts.Core.Utility
{
    public static class ExtensionMethods
    {
        public static T GetRootComponent<T>(this GameObject gameObject)
        {
            RootObjectReference rootObject = gameObject.GetComponent<RootObjectReference>();
            if (!rootObject)
            {
                T component = gameObject.GetComponent<T>();
                if (component != null)
                {
                    return component;
                }
                return default(T);
            }
            return rootObject.RootObject.GetComponent<T>();
        }
    }
}