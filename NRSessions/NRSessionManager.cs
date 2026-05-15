using System;
using NerdingRoom.Scripts.Core.NRStats;
using UnityEngine;
using UnityEngine.Events;

namespace NerdingRoom.Scripts.Core.NRSessions
{
    public enum ENRSessionState
    {
        None,
        Prepare,
        Started,
        Running,
        Paused,
        Finished,
        Interrupted
    }
    
    public class NRSessionManager : MonoBehaviour
    {
        public UnityEvent<ENRSessionState> OnSessionStateEvent = new();
        
        public float Session_DurationInSeconds;

        private NRStat Stat_SessionDuration;
        private NRStat Stat_SessionProgress;
        private ENRSessionState currentState = ENRSessionState.None;
        
        private void Awake()
        {
            NRStatSystem.Instance.RegisterEntity(Handles.Entity_SessionManager.Get());
            
            Stat_SessionDuration = NRStatSystem.Instance.AddStat(
                new NRStat(Handles.Session_TotalDuration.Get(), Session_DurationInSeconds),
                Handles.Entity_SessionManager.Get()
            );
            Stat_SessionProgress = NRStatSystem.Instance.AddStat(
                new NRStat(Handles.Session_Progress.Get(), 0),
                Handles.Entity_SessionManager.Get()
            );
            StartSession();
        }

        private void Update()
        {
            if (currentState == ENRSessionState.Running)
            {
                // double Stat_SessionProgress += deltaTime;
                Stat_SessionProgress.UpdateBaseValue(Stat_SessionProgress.GetCalculatedValue() + Time.deltaTime);

                if (Stat_SessionProgress.GetCalculatedValue() >= Stat_SessionDuration.GetCalculatedValue())
                {
                    StopSession();
                }
            }
        }
        
        public virtual void StartSession()
        {
            // DOTween.To(()=> Time.timeScale, x=> Time.timeScale = x, 1f, 1f).SetEase(Ease.InOutQuad).SetUpdate(true);
            Time.timeScale = 1;
            Stat_SessionProgress.UpdateBaseValue(0);
            OnSessionStateChanged(ENRSessionState.Started);
            OnSessionStateChanged(ENRSessionState.Running);
        }

        public virtual void StopSession()
        {
            OnSessionStateChanged(ENRSessionState.Finished);
            Time.timeScale = 0;
            // DOTween.To(()=> Time.timeScale, x=> Time.timeScale = x, 0, 1f).SetEase(Ease.InOutQuad).SetUpdate(true);
        }

        public void PauseSession()
        {
            OnSessionStateChanged(ENRSessionState.Paused);
        }

        public void ResumeSession()
        {
            OnSessionStateChanged(ENRSessionState.Running);
        }

        private void OnSessionStateChanged(ENRSessionState newState)
        {
            Debug.Log($"State Changed to {newState}");
            currentState = newState;
            OnSessionStateEvent.Invoke(newState);
        }
    }
}