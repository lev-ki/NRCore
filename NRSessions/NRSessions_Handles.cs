using NerdingRoom.Scripts.Core.NRHandles;

namespace NerdingRoom.Scripts.Core.NRSessions
{
    public static class Handles
    {
        [NRHandle("Entity.SessionManager")] public static NRHandleRef Entity_SessionManager;
        
        [NRHandle("Stat.Session.ProgressInSeconds")] public static NRHandleRef Session_Progress;
        [NRHandle("Stat.Session.TotalDurationInSeconds")] public static NRHandleRef Session_TotalDuration;
    }
}