using System.Collections.Generic;
using UnityEngine;

public class SkinSelectionHandle : GameBehaviour
{
    [SerializeField]
    private GameObject skinSelectionPanel;
    [SerializeField]
    private List<SkinGetData> catSkins;
    [SerializeField]
    private Transform placeHolder;
    private GameObject _currentSkin;
    private int skinIndex = 0;
    private List<GameObject> _alreadyInstanceCats = new List<GameObject>();
    private int _currentCurrency = 0;
    protected override void StartBehaviour()
    {
        skinSelectionPanel.SetActive(false);
        if (catSkins.Count > 0)
            OnSkinSelected(catSkins[0].gameObject);
        _currentCurrency = PlayerPrefs.GetInt("Currency");
    }

    private void OnSkinSelected(GameObject skin)
    {
        if (_currentSkin != null)
        {
            _alreadyInstanceCats.Add(skin);
            _currentSkin.SetActive(false);
        }
    _currentSkin = Instantiate(skin, placeHolder);
    }

    public void OnChangeSkin(int nextIteration)
    {
        int nextSkinIndex = skinIndex + nextIteration;
        if(nextSkinIndex>=catSkins.Count||nextSkinIndex<0)
            return;
        skinIndex = nextSkinIndex;
        OnSkinSelected(catSkins[skinIndex].gameObject);
    }

    public void OnExitChangeSkinMenu()
    {
        skinSelectionPanel.SetActive(false);
        if (_currentSkin == null)
            return;
        PlayerPrefs.SetString("PlayerSkin", _currentSkin.GetComponent<SkinData>().NameCode);
    }
}
