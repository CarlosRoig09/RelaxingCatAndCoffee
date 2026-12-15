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
        {
            string nameCode = PlayerPrefs.GetString("PlayerSkin");
                OnSkinSelected(nameCode==string.Empty? catSkins[0].gameObject : GetCatByNameCode(nameCode).gameObject);
            
        }
        _currentCurrency = PlayerPrefs.GetInt("Currency");
    }

    public void ShowSkinsPopUp()
    {
        skinSelectionPanel.SetActive(true);
    }

    private SkinGetData GetCatByNameCode(string nameCode)
    {
        int catSkinCode = 0;
        foreach (var cat in catSkins)
        {
            if (nameCode == cat.NameCode)
            {
                skinIndex = catSkinCode;
                return cat;
            }
            catSkinCode++;
        }
        return null;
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
        nextSkinIndex = nextSkinIndex >= catSkins.Count ? 0 : nextSkinIndex;
        nextSkinIndex = nextSkinIndex<0 ? catSkins.Count -1 : nextSkinIndex;
        skinIndex = nextSkinIndex;
        OnSkinSelected(catSkins[skinIndex].gameObject);
    }

    public void OnExitChangeSkinMenu()
    {
        skinSelectionPanel.SetActive(false);
        if (_currentSkin == null)
            return;
        PlayerPrefs.SetString("PlayerSkin", _currentSkin.GetComponent<SkinGetData>().NameCode);
    }
}
