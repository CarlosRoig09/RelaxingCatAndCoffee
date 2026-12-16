using System;
using System.Collections;
using System.Collections.Generic;
using Interfaces;
using personalLibrary;
using TimerSystem;
using UnityEngine;
using Utilities;
using Utilities.Managers.PauseSystem;

public class LevelManager : AbstractSingleton<LevelManager>, IWaitTheEvent
{
    private PuntuationController _punC;
    private EnergyController _enC;
    private CatAnimationController _catAnimationController;
    [SerializeField]
    private AnimationCurve _energyDifficultDecrease;
    private int _maxPuntuationReference = 1000;
    [SerializeField]
    private AnimationCurve _puntuationCurve;
    [SerializeField]
    private GameObject _coffeeBean;
    [SerializeField]
    private List<DifficultyData> difficultyDatas;
    public IDifficultyData CurrentDifficulty { get => _currentDifficulty; }
    private IDifficultyData _currentDifficulty;

    private bool _isPaused = false;

    public EnumLibrary.TypeOfEvent EventType { get => EnumLibrary.TypeOfEvent.AddACofee; set => throw new System.NotImplementedException(); }

    protected override void AwakeBehaviour()
    {
        base.AwakeBehaviour();
        _currentDifficulty = SelectDifficulty();

        _energyDifficultDecrease = _currentDifficulty.GetEnergyCurve();
        _puntuationCurve = _currentDifficulty.GetPuntuationCurve();
        _maxPuntuationReference = _currentDifficulty.GetMaxPuntuationReference();
    }
    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        _punC = GameObjectLibrary.Instance.PuntuationControllerScript;
        _enC = GameObjectLibrary.Instance.EnergyControllerScript;
        _catAnimationController = GameObjectLibrary.Instance.CatAnimationControllerScript;
        UIManager.Instance.ModifyPunHUD(_punC.Value);
        GameManager.Instance.SubscribeEvent(this);
    }

    void OnEnable()
    {
         if (_isPaused)
        {
            ResumeGame(true);
        }
    }

    private IDifficultyData SelectDifficulty()
    {
        string difficultyName = PlayerPrefs.GetString("Difficulty");
        if (difficultyName == string.Empty)
            difficultyName = "Normal";
        foreach(var difficulty in difficultyDatas)
        {
            if(difficulty.DifficultyName == difficultyName)
            {
                return difficulty;
            }
        }
        return null;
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
        GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick, EnumLibrary.Inputs.OnScroll, EnumLibrary.Inputs.OnScrollCancel, EnumLibrary.Inputs.OnEscClick });
       
        PauseManager.Instance.ResumeOnlyGameMechanics();
    }

    public void ResumeGame(bool desactivateUI = true)
    {
        _isPaused = false;
        GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnLeftClick, EnumLibrary.Inputs.OnEscClick, EnumLibrary.Inputs.OnScroll, EnumLibrary.Inputs.OnScrollCancel, EnumLibrary.Inputs.OnEscClick });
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
        float puntuationToMaxPuntuationToEvaluate = (float)_punC.Value/(float)_maxPuntuationReference;
        float puntuationDifficultyInfluence = _puntuationCurve.Evaluate(puntuationToMaxPuntuationToEvaluate);
        float puntuationAndEnergyDifficultyInfluence = puntuationDifficultyInfluence / energyInfluence;
        puntuationAndEnergyDifficultyInfluence = Mathf.Clamp(puntuationAndEnergyDifficultyInfluence, 0, 1.2f);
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
        int currentCurrency = PlayerPrefs.GetInt("Currency");
        float maxCurrency = _currentDifficulty.GetMaxCurrency();
        float puntuationPercentage = _punC.Value / (float)_maxPuntuationReference;
        float currencyEvaluate = (float)_currentDifficulty.GetCurrencyCurve().Evaluate(puntuationPercentage);
        float currencyToAdd = maxCurrency * currencyEvaluate;
        currentCurrency += Mathf.RoundToInt(currencyToAdd);
        PlayerPrefs.SetInt("CurrencyObtained", Mathf.RoundToInt(currencyToAdd));
        PlayerPrefs.SetInt("Currency",currentCurrency);
        GameManager.Instance.GameOver();
    }

    public void MethodForEvent(object value)
    {
        GameObjectLibrary.Instance.InputManager.SubscribeEvents(new EnumLibrary.Inputs[] { EnumLibrary.Inputs.OnRightClick });
        GameManager.Instance.DeSubscribeEvent(this);
    }
}

[Serializable]
public class DifficultyData: IDifficultyData
{
    [SerializeField]
    private DifficultySettings difficultySettings;

    public string DifficultyName => difficultySettings.DifficultyName;
    public float GetBlossomExtraSpeedUpByPercentage(float blossomSpeedY)
    {
        return blossomSpeedY + (blossomSpeedY * (difficultySettings.MaxExtraSpeedUpPercentage/100));
    }

    public float GetBlossomExtrStartSpeedByPercentage(float blossomSpeedY)
    {
       return blossomSpeedY + (blossomSpeedY * (difficultySettings.ExtraPercentageStartSpeedUp/100));
    }

    public float GetBlossomRandomSpawnTimeDelay()
    {
       return difficultySettings.RandomTimeDelay;
    }

    public AnimationCurve GetCurrencyCurve()
    {
        return difficultySettings.CurrencyByPuntuation;
    }

    public AnimationCurve GetEnergyCurve()
    {
        return difficultySettings.EnergyCurve;
    }

    public int GetHealthRecoverByDrinkingCoffee()
    {
        return difficultySettings.HealthRecover;
    }

    public int GetMaxBlossomQuantityForCoffee()
    {
        return difficultySettings.MaxBlossomQuantityForCoffee;
    }

    public float GetMaxBlossomSpawnTime()
    {
        return difficultySettings.MaxSpawnTime;
    }

    public int GetMaxCurrency()
    {
        return difficultySettings.MaxCurrencyReference;
    }

    public int GetMaxPlayerEnergy()
    {
        return difficultySettings.totalPlayerEnergy;
    }

    public int GetMaxPuntuationReference()
    {
       return difficultySettings.maxPuntuationReference;
    }

    public AnimationCurve GetPuntuationCurve()
    {
        return difficultySettings.PuntuationCurve;
    }

    public float GetSpecialBlossomSpawnRateMod()
    {
        return difficultySettings.SpecialBlossomSpawnRateMod;
    }
}

public interface IDifficultyData
{
    public int GetMaxPlayerEnergy();
    public int GetMaxPuntuationReference();

    public AnimationCurve GetPuntuationCurve();
    public AnimationCurve GetEnergyCurve();

    public float GetMaxBlossomSpawnTime();
    public float GetBlossomRandomSpawnTimeDelay();

    public float GetBlossomExtraSpeedUpByPercentage(float blossomSpeedY);
    public float GetBlossomExtrStartSpeedByPercentage(float blossomSpeedY);

    public float GetSpecialBlossomSpawnRateMod();

    public int GetMaxBlossomQuantityForCoffee();

    public int GetHealthRecoverByDrinkingCoffee();

    public int GetMaxCurrency();
    public AnimationCurve GetCurrencyCurve();
}