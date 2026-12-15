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
