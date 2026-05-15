#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;

namespace NerdingRoom.Scripts.Core.NRHandles.Editor
{
    [InitializeOnLoad]
    public static class NRHandleEditorSubsystem
    {
        private struct Request
        {
            public string Name;
            public string Subfolder;
            public System.Action<NRHandleSO> Callback;
                
            public Request(string name, string subfolder, System.Action<NRHandleSO> callback)
            {
                Name = name;
                Subfolder = subfolder;
                Callback = callback;
            }
        }

        private static readonly Queue<Request> _queue = new();

        static NRHandleEditorSubsystem()
        {
            EditorApplication.update += ProcessQueue;
        }

        public static void RequestHandle(string name, string subfolder = "", System.Action<NRHandleSO> callback = null)
        {
            if (string.IsNullOrEmpty(name))
                return;

            _queue.Enqueue(new Request(name, subfolder, callback));
        }

        private static void ProcessQueue()
        {
            if (_queue.Count == 0)
                return;
            
            for (int i = 0; i < 10; ++i)
            {
                var req = _queue.Dequeue();

                NRHandleSO handle = NRHandleSO.GetOrCreate(req.Name, req.Subfolder);
                req.Callback?.Invoke(handle);
                
                if (_queue.Count == 0)
                    return;
            }
        }
    }
}
#endif