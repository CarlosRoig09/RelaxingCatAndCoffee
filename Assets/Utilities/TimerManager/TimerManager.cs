using System;
using System.Collections.Generic;
using UnityEngine;
using Utilities.Managers.PauseSystem;
namespace TimerSystem{
public class TimerManager : AbstractSingleton<TimerManager>, IPausable
    {
    public List<Timer> ActiveTimers {get=>_activeTimers;}
    private List<Timer> _activeTimers = new List<Timer>();
    private List<Timer> _timersToAdd = new List<Timer>();
    private List<Timer> _timersToRemove = new List<Timer>();
    private bool _paused = false;
    protected override void StartBehaviour()
    {
       base.StartBehaviour();
       PauseManager.Instance.RegisterPausable(this);
    }

    void OnDisable()
    {
       PauseManager.Instance?.UnregisterPausable(this);
    }
    // Update is called once per frame
    protected override void UpdateBehaviour(float time)
    {
        if (_paused)
            return;
        UpdateTimers(time);
    }

    public Timer CreateTimer(float time, bool startOnCreate = true, bool isPausable = true, TimerType timerType = TimerType.Descend, Action onTimerStart = null, Action<float> onTimerUpdate = null, Action onTimerComplete = null)
    {
     if(time<0){
        Debug.LogError("The time value given was negative and time can't be negative.");
        return null;
     }
        Timer currentTimer = new Timer(time,timerType, isPausable, onTimerStart,onTimerUpdate,onTimerComplete);
        _timersToAdd.Add(currentTimer);
      return currentTimer;   
    }

    public void StartTimer(Timer timerToStart)
    {
        if (timerToStart == null)
        {
            Debug.LogError("Timer given to start is null.");                
            return;
        }
        if (!_timersToAdd.Contains(timerToStart))
        {
            _timersToAdd.Add(timerToStart);
        }
        timerToStart.StartTimer();      
    }

    private void UpdateTimers(float deltaTime)
    {
      if(_timersToAdd.Count > 0)
       {
         AddNewTimers();
       }
      foreach(Timer activeTimer in _activeTimers)
      {
        if (activeTimer.IsRunning && !activeTimer.IsPaused)
        {
          activeTimer.UpdateTimer(deltaTime);
          if (!activeTimer.IsRunning)
            {
              _timersToRemove.Add(activeTimer);        
            }          
        }       
      }
      if(_timersToRemove.Count>0){
      RemoveNotRunningTimers();   
      }
    }
    private void RemoveNotRunningTimers()
    {
       foreach(Timer timerToRemove in _timersToRemove)
        {
            _activeTimers.Remove(timerToRemove);    
        }
        _timersToRemove.Clear();     
    }

    private void AddNewTimers()
    {
       foreach (Timer timerToAdd in _timersToAdd)
       {
            _activeTimers.Add(timerToAdd);
            StartTimer(timerToAdd);
       }
       _timersToAdd.Clear();
    }

    public void ModifyTimer(Timer timer,float? newTime = null, TimerType? timerType = null, Action onTimerStart = null, Action<float> onTimerUpdate = null, Action onTimerComplete = null)
    {
        if(timer==null)
            return;
        if (newTime != null)
        {
           timer.TotalTime = (float)newTime;
           timer.StartTimer();     
        }
        if (timerType != null)
        {
           timer.Type = (TimerType)timerType;
           timer.StartTimer();           
        }
        if (onTimerStart != null)
        {
           timer.OnTimerStart = onTimerStart;     
        }
        if (onTimerUpdate != null)
        {
           timer.OnTimerUpdate = onTimerUpdate;     
        }
        if (onTimerComplete != null)
        {
            timer.OnTimerComplete = onTimerComplete;    
        }      
    }

        public void OnPause()
        {
           _paused = true;
        }

        public void OnResume()
        {
            _paused = false;
        }

        public GameScriptType GameScriptType()
        {
            return Type;
        }
    }
}
