using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CoffeeData", menuName = "ScriptableObjects/Data/Item/CoffeeData")]
public class CoffeeData : ScriptableObject
{
    public int Energy;
    public float Countdown;
    public float Time; 
}
