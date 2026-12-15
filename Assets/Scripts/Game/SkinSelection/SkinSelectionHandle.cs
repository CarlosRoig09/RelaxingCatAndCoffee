using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SkinSelectionHandle : GameBehaviour
{
    [SerializeField]
    private GameObject skinSelectionPanel;
    [SerializeField]
    private TMP_Text currentCurrencyTxt;
    [SerializeField]
    private TMP_Text currencyNeededTxt;
    [SerializeField]
    private List<SkinGetData> catSkins;
    [SerializeField]
    private Transform placeHolder;
    private GameObject _currentSkin;
    private int skinIndex = 0;
    private List<GameObject> _alreadyInstanceCats = new List<GameObject>();
    private int _currentCurrency = 0;

    private const string TXT_CURRENCY_NEEDED = "Currency to unlock";
    private const string TXT_CURRENCY_UNLOCKED = "Unlocked";
    private const string TXT_OWN_CURRENCY = "Currency Obtained";
    protected override void StartBehaviour()
    {
        skinSelectionPanel.SetActive(false);
        if (catSkins.Count > 0)
        {
            foreach (var cat in catSkins)
            {
               GameObject catSkinGameObject = Instantiate(cat.gameObject, placeHolder);
                if (cat.MoneyRequired > _currentCurrency)
                {
                    if(catSkinGameObject.TryGetComponent<SpriteRenderer>(out var spriteRenderer))
                    {
                        spriteRenderer.color -= new Color(0, 0, 0, spriteRenderer.color.a * 0.5f);
                    }
                }
                catSkinGameObject.SetActive(false);
                _alreadyInstanceCats.Add(catSkinGameObject);
            }
            string nameCode = PlayerPrefs.GetString("PlayerSkin");
                OnSkinSelected(nameCode==string.Empty? catSkins[0].gameObject : GetCatByNameCode(nameCode).gameObject);            
        }
        _currentCurrency = PlayerPrefs.GetInt("Currency");
        currentCurrencyTxt.text = TXT_OWN_CURRENCY + " " + _currentCurrency;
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
            _currentSkin.SetActive(false);
        }
        _currentSkin = _alreadyInstanceCats[skinIndex];
        _currentSkin.SetActive(true);
        currencyNeededTxt.text = _currentCurrency < catSkins[skinIndex].MoneyRequired ? TXT_CURRENCY_NEEDED + " " + catSkins[skinIndex].MoneyRequired : TXT_CURRENCY_UNLOCKED;
    }
    public void OnChangeSkin(int nextIteration)
    {
        int nextSkinIndex = skinIndex + nextIteration;
        nextSkinIndex = nextSkinIndex >= _alreadyInstanceCats.Count ? 0 : nextSkinIndex;
        nextSkinIndex = nextSkinIndex<0 ? _alreadyInstanceCats.Count -1 : nextSkinIndex;
        skinIndex = nextSkinIndex;
        OnSkinSelected(_alreadyInstanceCats[skinIndex].gameObject);
    }

    public void OnExitChangeSkinMenu()
    {
        skinSelectionPanel.SetActive(false);
        if (_currentSkin == null)
            return;
        if (_currentCurrency >= catSkins[skinIndex].MoneyRequired)
            PlayerPrefs.SetString("PlayerSkin", _currentSkin.GetComponent<SkinGetData>().NameCode);
    }
}
