using UnityEngine;
using UnityEngine.SceneManagement;
using personalLibrary;
using Interfaces;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public enum GameFinish
{
    Win,
    Lose
}
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("Game Manager is NULL");
            }
            return _instance;
        }
    }
    public delegate void StartGame();
    public event StartGame OnStartGame;
    private EnumLibrary.Scene _scene;
    private bool _calledStartGame;
    public delegate void ChangeScene(string scene);
    private bool _menuActions;
    private bool _gameOverActions;
    private int _puntuation;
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
        _calledStartGame = false;
        _menuActions = false;
        _gameOverActions = false;
        PlayerPrefs.SetString("Difficulty", "Normal");
    }
   
    public void SubscribeEvent(IWaitTheEvent waitTheEvent)
    {
        IHaveTheEvent[] eventors = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.InstanceID).OfType<IHaveTheEvent>().ToArray();
        foreach (IHaveTheEvent eventor in eventors)
        {
                if (eventor.Type == waitTheEvent.Type)
                {
                    eventor.IHTEvent +=waitTheEvent.MethodForEvent ;
                }
        }
    }

    public void DeSubscribeEvent(IWaitTheEvent waitTheEvent)
    {
        IHaveTheEvent[] eventors = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.InstanceID).OfType<IHaveTheEvent>().OfType<IHaveTheEvent>().ToArray();
        foreach (IHaveTheEvent eventor in eventors)
        {
            if (eventor.Type == waitTheEvent.Type)
            {
                eventor.IHTEvent -= waitTheEvent.MethodForEvent;
            }
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        LoadScene(EnumLibrary.Scene.GameOverScreen);
    }

    public void ExitGameScene()
    {
        _puntuation = GameObjectLibrary.Instance.PuntuationControllerScript.Value;
    }

    public void LoadScene(EnumLibrary.Scene escena,string difficulty = "")
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            ExitGameScene();
        }
        switch (escena)
        {
            case EnumLibrary.Scene.GameScreen:

                _calledStartGame = false;
                _puntuation = 0;
                AudioManager.instance.Stop("MenuTheme");
                AudioManager.instance.Play("Theme");
                PlayerPrefs.SetString("Difficulty", difficulty);
                SceneManager.LoadScene("GameScene");
                break;
            case EnumLibrary.Scene.GameMenu:
                AudioManager.instance.Stop("Theme");
                AudioManager.instance.Play("MenuTheme");
                _menuActions = false;
                SceneManager.LoadScene("Menu");
                break;
            case EnumLibrary.Scene.GameOverScreen:
                AudioManager.instance.Stop("Theme");
                _gameOverActions = false;
                SceneManager.LoadScene("GameOver");
                break;
            default:
                break;
       }

    }
}