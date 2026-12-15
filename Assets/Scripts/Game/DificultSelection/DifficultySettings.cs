using UnityEngine;

[CreateAssetMenu(fileName = "DifficultySettings", menuName = "ScriptableObjects/DifficultySettings")]
public class DifficultySettings : ScriptableObject
{
    public string DifficultyName = "Normal";
    [Header("Integer Values")]
    public int totalPlayerEnergy = 100;
    public int maxPuntuationReference = 1000;
    public AnimationCurve PuntuationCurve;
    public AnimationCurve EnergyCurve;

    [Header("Blossom Values")]
    public float MaxSpawnTime = 10.5f;
    public float RandomTimeDelay = 1.5f;
    [Range(0f,100f)]
    public float ExtraPercentageStartSpeedUp = 0f;
    [Range(0f, 100f)]
    public float MaxExtraSpeedUpPercentage = 15f;
    public float SpecialBlossomSpawnRateMod = 15;

    [Header("Coffee")]
    public int MaxBlossomQuantityForCoffee = 5;
    public int HealthRecover = 25;

    [Header("Currency")]
    public int MaxCurrencyReference = 150;
    public AnimationCurve CurrencyByPuntuation;
}
