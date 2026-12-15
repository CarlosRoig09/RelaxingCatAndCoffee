
using System.Collections.Generic;
using personalLibrary;
using UnityEngine;

public class GiveSkinData : GameBehaviour
{
    [SerializeField]
    private List<SkinData> skins;
    private CatAnimationController _animationController;

    private const string BASE_SKIN_NAMECODE = "Skin_0";

    protected override void StartBehaviour()
    {
        base.StartBehaviour();
        _animationController = GameObjectLibrary.Instance.CatAnimationControllerScript;
        string namecode = PlayerPrefs.GetString("PlayerSkin");
        if(namecode==string.Empty)
            namecode = BASE_SKIN_NAMECODE;
        foreach (var skinData in skins)
        {
            if (skinData.NameCode == namecode)
            {
                _animationController.SetSkinAnimations(skinData.IdleAnimation, skinData.LateIdleAnimation, skinData.RightRun, skinData.LeftRun, skinData.Attack);
                return;
            }
        }
    }
}
