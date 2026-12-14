using personalLibrary;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndScreenBehaivour : MonoBehaviour
{
    [SerializeField]
    private float endScreenTime = 0.8f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out BlossomBehaivour blossomBehaivour))
        {
            LevelManager.Instance.OnEndScreenReach(endScreenTime, blossomBehaivour, blossomBehaivour.GivePuntuation(EnumLibrary.PunType.Negative),blossomBehaivour.LoseEnergy());
        }
    }
}
