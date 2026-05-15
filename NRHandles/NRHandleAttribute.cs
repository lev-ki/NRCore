using System;

namespace NerdingRoom.Scripts.Core.NRHandles
{
    [AttributeUsage(AttributeTargets.Field)]
    public class NRHandleAttribute : Attribute
    {
        public readonly string Name;
        public readonly string Subfolder;
        
        public NRHandleAttribute(string name, string subfolder = "")
        {
            Name = name;
            Subfolder = subfolder;
        }
    }
}