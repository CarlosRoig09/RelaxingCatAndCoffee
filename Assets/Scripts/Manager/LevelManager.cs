using System;
using System.Collections;
using System.Collections.Generic;
using Interfaces;
using personalLibrary;
using TimerSystem;
using UnityEngine;
using Utilities;
using Utilities.Managers.PauseSystem;
using static UnityEngine.EventSystems.EventTrigger;

public class LevelManager : AbstractSingleton<LevelManager>, IWaitTheEvent
{
    private PuntuationController _punC;
    private EnergyController _enC;
    [SerializeField]
    private int _maxEnergyValue;
    private static LevelManager _instance;
    private CatAnimationController _catAnimationController;
    [SerializeField]
    private AnimationCurve _energyDifficultDecrease;
    [SerializeField]
    private int maxPuntuationReference = 1000;
    [SerializeField]
    private AnimationCurve _puntuationCurve;
    [SerializeField]
    private GameObject _coffeeBean;

    private bool _isPaused = false;

    public EnumLibrary.TypeOfEvent EventType { get => EnumLibrary.TypeOfEvent.AddACofee; set => throw new System.NotImplementedException(); }

    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        _punC = GameObjectLibrary.Instance.PuntuationControllerScript;
        _enC = GameObjectLibrary.Instance.EnergyControllerScript;
        _catAnimationController = GameObjectLibrary.Instance.CatAnimationControllerScript;
        _enC.Value = _maxEnergyValue;
        UIManager.Instance.ModifyPunHUD(_punC.Value);
        UIManager.Instance.ModifyEnergyHUD(_enC.Value);
        GameManager.Instance.SubscribeEvent(this);
    }

    void OnEnable()
    {
         if (_isPaused)
        {
            ResumeGame(true);
        }
    }

    void OnDisable()
    {

    }

    public void PauseGame(bool activeUI = true)
    {
        _isPaused = true;
        GameObjectLibrary.Instance.InputManager.DesubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick, EnumLibrary.Inputs.OnScroll, EnumLibrary.Inputs.OnScrollCancel, EnumLibrary.Inputs.OnEscClick });
        if(activeUI)
            UIManager.Instance.PauseMenu();
        PauseManager.Instance.PauseGame();
    }

    public void PauseOnlyGameMechanics()
    {
        _isPaused = true;
        GameObjectLibrary.Instance.InputManager.DesubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick, EnumLibrary.Inputs.OnScroll, EnumLibrary.Inputs.OnScrollCancel, EnumLibrary.Inputs.OnEscClick });

        PauseManager.Instance.PauseOnlyGameMechanics();
    }

    public void ResumeGameMechanics()
    {
        _isPaused = false;
        GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick });
       
        PauseManager.Instance.ResumeOnlyGameMechanics();
    }

    public void ResumeGame(bool desactivateUI = true)
    {
        _isPaused = false;
        GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick });
        if(desactivateUI)
            UIManager.Instance.ClosePause();
        PauseManager.Instance.ResumeGame();
    }

    public void DelayGame(float delay)
    {
        Time.timeScale = delay;
    }



    public void OnEndScreenReach(float time, BlossomBehaivour blossomBehaivour, int puntuation, int energy)
    {
        GameObjectLibrary.Instance.InputManager.DesubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick, EnumLibrary.Inputs.OnScroll, EnumLibrary.Inputs.OnScrollCancel, EnumLibrary.Inputs.OnEscClick });
        StopGameMomentum(time, puntuation, energy, blossomBehaivour);
    }

    //Provisional Impact Frame
    private void StopGameMomentum(float time, int puntuation, int energy, BlossomBehaivour blossomBehaivour)
    {
        PauseOnlyGameMechanics();
        TimerManager.Instance.CreateTimer(time, onTimerComplete: () =>
        {
            ModifyEnergy(energy);
            ModifyPuntuation(puntuation);
            ObjectPoolManager.Instance.DesactivatePooledObject(blossomBehaivour, blossomBehaivour.gameObject);
            ResumeGameMechanics();
            GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick, EnumLibrary.Inputs.OnScroll, EnumLibrary.Inputs.OnScrollCancel, EnumLibrary.Inputs.OnEscClick });
        });
    }


    private void NotifyHitToThePlayer(float mod)
    {
        if (mod < 0)
        {
            AudioManager.instance.Play("GetHit");
            _catAnimationController.ChangeLayer(1, 1);
            TimerManager.Instance.CreateTimer(0.3f, onTimerComplete:()=> ChangePlayerStates(1, 0));
        }
        else
        {
            _catAnimationController.ChangeLayer(2, 1);
            TimerManager.Instance.CreateTimer(0.3f, onTimerComplete: () => ChangePlayerStates(2, 0));
        }
    }

    private void ChangePlayerStates(int layer, float weight)
    {
        _catAnimationController.ChangeLayer(layer, weight);
    }

    public float CurrentPuntuationCurve()
    {
        float energyToMaxEnergyeToEvaluate = (float)_enC.Value/(float)_enC.StartValue;
        float energyInfluence = _energyDifficultDecrease.Evaluate(energyToMaxEnergyeToEvaluate);
        float puntuationToMaxPuntuationToEvaluate = (float)_punC.Value/(float)maxPuntuationReference;
        float puntuationAndEnergyDifficultyInfluence = _puntuationCurve.Evaluate(puntuationToMaxPuntuationToEvaluate) * energyInfluence;
        return puntuationAndEnergyDifficultyInfluence;
    }

    public int CurrentPuntuation()
    {
        return _punC.Value;
    }

    public void ModifyEnergy(int modEn)
    {
        NotifyHitToThePlayer(modEn);
        _enC.ModifyValue(modEn);
        UIManager.Instance.ModifyEnergyHUD(_enC.Value);
        if (_enC.IsEnergyExahusted())
        {
            CallGameOver();
        }
    }

    public void ModifyPuntuation(int modPun)
    {
        _punC.ModifyValue(modPun);
        _punC.IsPuntuationBelow0();
        UIManager.Instance.ModifyPunHUD(_punC.Value);
    }

    public void CallGameOver()
    {
        GameManager.Instance.GameOver();
    }

    public void MethodForEvent(object value)
    {
        GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnRightClick });
        GameManager.Instance.DeSubscribeEvent(this);
    }
}