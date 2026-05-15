using UnityEngine;

namespace NerdingRoom.Scripts.Core.Utility
{
    public class ToolBox : Singleton<ToolBox>
    {
        protected ToolBox() { } // guarantee this will be always a singleton only - can't use the constructor!
        public Camera MainCamera;

        private void Start()
        {
            DontDestroyOnLoad(this);
        }
    }
}