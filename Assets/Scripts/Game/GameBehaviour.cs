using Unity.VisualScripting;
using UnityEngine;
public enum GameScriptType
{
    Singelton,
    Physics,
    Mechanics,
    UIAndAnimations,
}
//Better as interface
public abstract class GameBehaviour : MonoBehaviour
{
    public GameScriptType Type { get => _type;}
    [SerializeField]
    private GameScriptType _type = GameScriptType.Mechanics;
    public int Index { get => _index; set => _index = value; }
    protected int _index;

    
    public void AwakeIt()=>AwakeBehaviour();
    public void StartIt() => StartBehaviour();
    public void FixedUpdateIt() => FixedUpdateBehaviour(Time.fixedDeltaTime);
    public void UpdateIt(float timeDeltaTime) =>  UpdateBehaviour(timeDeltaTime);
    public void LateUpdateIt() => LateUpdateBehaviour(Time.deltaTime);

    //Provisional
    protected void RegisterOnGameBehaviourController()
    {
        GameBehaviourController gameBehaviourController = FindFirstObjectByType<GameBehaviourController>();
        gameBehaviourController.RegisterGameBehaviour(this);
    }
    protected virtual void AwakeBehaviour()
   {
      
   }
   protected virtual void OnEnableBehaviour()
   {

   } 
   // Start is called once before the first execution of Update after the MonoBehaviour is created
   protected virtual void StartBehaviour()
   {

   }
    
   protected virtual void FixedUpdateBehaviour(float fixedDeltatime)
   {
        if (!gameObject.activeInHierarchy)
            return;
    }

    // Update is called once per frame
   protected virtual void UpdateBehaviour(float deltaTime)
   {
        if (!gameObject.activeInHierarchy)
            return;
   }

    protected virtual void LateUpdateBehaviour(float deltaTime)
    {
        if (!gameObject.activeInHierarchy)
            return;
    }

    protected virtual void OnDisableBehaviour()
    {

    }

    protected virtual void OnDestroyBehaviour()
    {

    }
}
