using UnityEngine;
using UnityEngine.SceneManagement;
using personalLibrary;
using Interfaces;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.InputSystem;

//Game manager is deprecable, since is more like a Scene Loader that passes by the puntuation and an event handel.
//It's functions should be divided by the LevelManager to pass the puntuation, a scene loader script and a event handle script 
public class GameManager : AbstractSingleton<GameManager>
{
    private static GameManager _instance;

    public delegate void StartGame();
    public event StartGame OnStartGame;
    public delegate void ChangeScene(string scene);
    protected override void AwakeBehaviour()
    {
        base.AwakeBehaviour();
        if (_instance != null)
            Destroy(gameObject);
        else
        {
            _instance = this;
        }
    }
    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        base.StartBehaviour();
        PlayerPrefs.SetString("Difficulty", "Normal");
    }
   
    public void SubscribeEvent(IWaitTheEvent waitTheEvent)
    {
        IHaveTheEvent[] eventors = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.InstanceID).OfType<IHaveTheEvent>().ToArray();
        foreach (IHaveTheEvent eventor in eventors)
        {
                if (eventor.Type == waitTheEvent.EventType)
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
            if (eventor.Type == waitTheEvent.EventType)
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
        PlayerPrefs.SetInt("Puntuation",GameObjectLibrary.Instance.PuntuationControllerScript.Value);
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
                AudioManager.instance.Stop("MenuTheme");
                AudioManager.instance.Play("Theme");
                PlayerPrefs.SetString("Difficulty", difficulty);
                SceneManager.LoadScene("GameScene");
                break;
            case EnumLibrary.Scene.GameMenu:
                AudioManager.instance.Stop("Theme");
                AudioManager.instance.Play("MenuTheme");
                SceneManager.LoadScene("Menu");
                break;
            case EnumLibrary.Scene.GameOverScreen:
                AudioManager.instance.Stop("Theme");
                SceneManager.LoadScene("GameOver");
                break;
            default:
                break;
       }

    }

    public EnumLibrary.Scene GetActiveScene()
    {
        switch (SceneManager.GetActiveScene().name)
        {
            case "GameScene":
                return EnumLibrary.Scene.GameScreen;
            case "Menu":
                return EnumLibrary.Scene.GameMenu;
            case "GameOver":
                return EnumLibrary.Scene.GameOverScreen;
            default:
                return EnumLibrary.Scene.GameOverScreen;
        }
    }
}