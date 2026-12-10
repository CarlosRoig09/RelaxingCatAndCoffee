using personalLibrary;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("UI Manager is NULL");
            }
            return _instance;
        }
    }
    private GameObject[] _coffees;
    public GameObject[] Cofees { get => _coffees; }
    private int _cofeesCount;
    public int CofesCount { get => _cofeesCount; }
    private bool _firstTime;
    private GameObject _pauseMenu;
    private GameObject _settingPopUp;
    private GameObject _difficultyPopUp;
    private void Awake()
    {
        if (_instance != null)
            Destroy(gameObject);
        else
        {
            DontDestroyOnLoad(gameObject);
            _instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        GameManager.Instance.OnStartGame += OnStartGame;
    }

    void OnStartGame()
    {
        _coffees = new GameObject[GameObjectLibrary.Instance.CofeePanel.transform.childCount];
        for (int i = 0; i < _coffees.Length; i++)
        {
            _coffees[i] = GameObjectLibrary.Instance.CofeePanel.transform.GetChild(i).gameObject;
        }
        _cofeesCount = 0;
        ClickButton(EnumLibrary.ButtonType.Shift,true);
        _firstTime= true;
        _pauseMenu = GameObject.Find("PausePanel");
        _pauseMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HideSettingsPopUp()
    {
       _settingPopUp = GameObject.Find("SettingPopUp");
        _settingPopUp.SetActive(false);
    }

    public void ShowSettingsPopUp()
    {
        _settingPopUp.SetActive(true);
    }

    public void ShowDifficultyPanel()
    {
        _difficultyPopUp.SetActive(true);
    }

    public void ModifyPunHUD(int puntuation)
    {
        GameObjectLibrary.Instance.PuntuationText.text = puntuation.ToString();
    }

    public void ShowPuntuationGameOver(int puntuation)
    {
        GameObject.Find("Puntuation").GetComponent<TMP_Text>().text= puntuation.ToString();
    }

    public void ModifyEnergyHUD(float energy)
    {
        energy /= 100;
        GameObjectLibrary.Instance.EnergySlider.value = energy;
    }

    public void AddCofeeHUD()
    {
        if (_firstTime)
        {
            ClickButton(EnumLibrary.ButtonType.Shift,false);
            _firstTime = false;
        }
        _coffees[_cofeesCount].GetComponent<SpritesMethods>().ChangeSpriteToTheNextOne();
        _coffees[_cofeesCount].GetComponent<Animator>().SetBool("Smoke", true);
        _cofeesCount += 1;
    }

    public void RemoveCofeeHUD()
    {
        _coffees[_cofeesCount-1].GetComponent<SpritesMethods>().ChangeSpriteToTheNextOne();
        _coffees[_cofeesCount-1].GetComponent<Animator>().SetBool("Smoke", false);
        _cofeesCount -= 1;
    }

    public void CountCofee(int id,int count, int maxCount)
    {
        int limit;
        switch (id)
        {
            case 0:
                limit = _coffees.Length-2;
                break;
            case 1:
                limit = _coffees.Length-1;
                break;
            default:
                limit = _coffees.Length-2;
                break;
        }
        _coffees[limit].GetComponent<TMP_Text>().text = count + "/" + maxCount;
    }

    public void ClickButton(EnumLibrary.ButtonType buttonType,bool selected)
    {
        GameObject[] buttonObject = new GameObject[0];
        switch(buttonType)
        {
            case EnumLibrary.ButtonType.A:
                buttonObject = new GameObject[] { GameObjectLibrary.Instance.AButton };
                break;
            case EnumLibrary.ButtonType.D:
                buttonObject = new GameObject[] { GameObjectLibrary.Instance.DButton };
                break;
            case EnumLibrary.ButtonType.Enter:
                buttonObject = GameObjectLibrary.Instance.EnterButton;
                break;
            case EnumLibrary.ButtonType.Shift:
                buttonObject = GameObjectLibrary.Instance.ShiftButton;
                break;
            case EnumLibrary.ButtonType.Esc:
                buttonObject = GameObjectLibrary.Instance.EscButton;
                break;
        }
        foreach(var button in buttonObject)
        {
            button?.GetComponent<SpritesMethods>().ChangeToSpecificSprite(selected ? 1:0);
        }
    }

    public void MenuButton()
    {
        GameManager.Instance.LoadScene(EnumLibrary.Scene.GameMenu,string.Empty);
    }

    public void GameButton(string difficulty)
    {
        GameManager.Instance.LoadScene(EnumLibrary.Scene.GameScreen,difficulty);
    }

    public void RetryButton()
    {
        string difficulty = PlayerPrefs.GetString("Difficulty");
        GameManager.Instance.LoadScene(EnumLibrary.Scene.GameScreen, difficulty);
    }

    public void PauseButton()
    {
        LevelManager.Instance.PauseGame();
    }

    public void ResumeButton()
    {
        ClickButton(EnumLibrary.ButtonType.Esc, false);
        LevelManager.Instance.ResumeGame();
    }

    public void PauseMenu()
    {
        _pauseMenu.SetActive(true);
    }
    public void ClosePause()
    {
        _pauseMenu.SetActive(false);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
}
