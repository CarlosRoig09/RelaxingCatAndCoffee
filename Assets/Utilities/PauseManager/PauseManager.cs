using System;
using System.Collections.Generic;
using TimerSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Utilities;

namespace Utilities.Managers.PauseSystem
{
   
    public class PauseManager : AbstractSingleton<PauseManager>
    {
        private bool _isGamePaused = false;
        private bool _isMechanicPaused = false;
        private readonly List<IPausable> _pausableComponents = new List<IPausable>(); 
        private readonly List<IPausable> _pausableGameplayComponents = new List<IPausable>();
        public UnityEvent onGamePaused;
        public UnityEvent onGameResumed;
        //It Should Be a Singelton
        [SerializeField]
        private GameBehaviourController GameBehaviourController;
        public bool IsGamePaused => _isGamePaused;  

        #region Pause_Control

        
        public void PauseGame()
        {
            if (_isGamePaused) return;

            _isGamePaused = true;
            _isMechanicPaused = true;
 
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            onGamePaused?.Invoke();
            foreach (var pausable in _pausableComponents)
            {
                pausable?.OnPause();  
            }
        }

        public void PauseOnlyGameMechanics()
        {
            if (_isMechanicPaused) return;

            _isMechanicPaused = true;


            foreach (var pausable in _pausableGameplayComponents)
            {
                pausable?.OnPause();
            }
        }

        public void ResumeOnlyGameMechanics()
        {
            if (!_isMechanicPaused) return;

            _isMechanicPaused = false;

            foreach (var pausable in _pausableGameplayComponents)
            {
                pausable?.OnResume();
            }
        }
       
        public void ResumeGame()
        {
            if (!_isGamePaused) return;

            _isGamePaused = false;
            _isMechanicPaused = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            onGameResumed?.Invoke();
            foreach (var pausable in _pausableComponents)
            {
                pausable?.OnResume();  
            }
        }

        
        public void TogglePauseGame()
        {
            // if (_isGamePaused)
            // {
            //     if(MainMenuManager.Instance.IsInPauseMenu())
            //     {
            //         ResumeGame();
            //     } else
            //     {
            //         MainMenuManager.Instance.UseBackButton();
            //     }
            // }
            // else
            // {
            //     PauseGame();
            // }
        }

       
        public bool GetIsGamePaused()
        {
            return _isGamePaused;
        }

        #endregion

        #region Pausable_Components_Management

        
        public void RegisterPausable(IPausable pausable)
        {
            if (pausable == null)
            {
                Debug.LogError("Tried to register a null IPausable component.", this);
                return;
            }

            if (!_pausableComponents.Contains(pausable))
            {
                _pausableComponents.Add(pausable);
            }
            if (!_pausableGameplayComponents.Contains(pausable))
            {
                if (pausable.GameScriptType() == GameScriptType.Mechanics || 
                    pausable.GameScriptType() == GameScriptType.UIAndAnimations ||
                    pausable.GameScriptType()== GameScriptType.Physics)
                {
                    _pausableGameplayComponents.Add(pausable);
                }
            }
        }

       
        public void UnregisterPausable(IPausable pausable)
        {
            if (!gameObject)
            {
                return;
            }
            if (pausable == null)
            {
                Debug.LogError("Tried to unregister a null IPausable component.", this);
                return;
            }

            _pausableComponents.Remove(pausable);
        }

        #endregion
    }
}