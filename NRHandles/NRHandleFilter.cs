using System;
using UnityEngine;

namespace NerdingRoom.Scripts.Core.NRHandles
{
    [AttributeUsage(AttributeTargets.Field)]
    public class NRHandleFilterAttribute : PropertyAttribute
    {
        public readonly string Pattern;

        public NRHandleFilterAttribute(string pattern = "")
        {
            Pattern = pattern;
        }
    }
}
