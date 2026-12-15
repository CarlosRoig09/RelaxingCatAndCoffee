using System;
using System.Collections.Generic;
using UnityEngine;

public class SkinGetData : MonoBehaviour
{
    [SerializeField]
    private SkinData m_SkinData;
    public string NameCode => m_SkinData.NameCode;
    public int MoneyRequired => m_SkinData.MoneyRequired;
}


[CreateAssetMenu(fileName = "SkinData.asset", menuName = "ScriptableObjects/Data/SkinData")]
public class SkinData : ScriptableObject
{
    public string NameCode;
    public int MoneyRequired;
    public AnimationClip IdleAnimation;
    public AnimationClip LateIdleAnimation;
    public AnimationClip LeftRun;
    public AnimationClip RightRun;
    public AnimationClip Attack;
}
