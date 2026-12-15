using System;
using System.Collections.Generic;
using UnityEngine;

public class SkinGetData : MonoBehaviour
{
    [SerializeField]
    private SkinData m_SkinData;
    public string NameCode => m_SkinData.NameCode;
}


public class SkinData : ScriptableObject
{
    public string NameCode;
    public Animation IdleAnimation;
    public Animation LateIdleAnimation;
    public Animation LeftRun;
    public Animation RightRun;
    public Animation Attack;
}
