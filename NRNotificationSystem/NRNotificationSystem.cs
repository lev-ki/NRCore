using NerdingRoom.Scripts.Core.Utility;
using UnityEngine;
using UnityEngine.Localization;

namespace NerdingRoom.Scripts.Core.NRNotificationSystem
{
    public class NRNotificationSystem : Singleton<NRNotificationSystem>
    {
        public static void ShowSimpleNotification(LocalizedString inMessage)
        {
            Debug.Log("SIMPLE NOTIFICATION: " + inMessage.GetLocalizedString());
        }

        public static void ShowNotificationPopup(LocalizedString inTitle, LocalizedString inMessage,
            LocalizedString inConfirm, LocalizedString inCancel = null)
        {
            if (inCancel == null)
            {
                Debug.Log("SIMPLE NOTIFICATION: " + inTitle.GetLocalizedString() + " :: " +
                          inMessage.GetLocalizedString() + "\n[" + inConfirm.GetLocalizedString() + "]");
            }
            else
            {
                Debug.Log("SIMPLE NOTIFICATION: " + inTitle.GetLocalizedString() + " :: " + inMessage.GetLocalizedString() +  "\n[" + inConfirm.GetLocalizedString() + "] [" + inCancel.GetLocalizedString()  + "]");
            }
        }
    }
}