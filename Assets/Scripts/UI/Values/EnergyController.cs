using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Interfaces;
public class EnergyController : ModificableValue
{
    protected override void StartBehaviour()
    {
        startValue = LevelManager.Instance.CurrentDifficulty.GetMaxPlayerEnergy();
        UIManager.Instance.ModifyEnergyHUD(startValue);
        base.StartBehaviour();
    }
    public bool IsEnergyExahusted()
    {
        if(modValue>startValue)
            modValue = startValue;
        return modValue <= 0;
    }
}
