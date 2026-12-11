using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameBehaviourController : MonoBehaviour
{
    [SerializeField]
    private GameBehaviour[] gameBehaviours;

    private List<GameBehaviour> _singelton = new List<GameBehaviour>();
    private List<GameBehaviour> _physics = new List<GameBehaviour>();
    private List<GameBehaviour> _meachanics = new List<GameBehaviour>();
    private List<GameBehaviour> _UI = new List<GameBehaviour>();

    private bool _pauseOnlyMechanics = false;

    private void Awake()
    {
        int id = 0;
       foreach (var gameBehaviour in gameBehaviours)
       {
            gameBehaviour.Index = id;
            id++;
            RegisterGameBehaviour(gameBehaviour);
       }
       foreach (var singelton in _singelton)
       {
            singelton.AwakeIt();
       }
       foreach(var physic in _physics)
        {
            physic.AwakeIt();
        }
       foreach(var mechanic in _meachanics)
        {
            mechanic.AwakeIt();
        }
       foreach(var ui in _UI)
        {
            ui.AwakeIt();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var singelton in _singelton)
        {
            singelton.StartIt();
        }
        foreach (var physic in _physics)
        {
            physic.StartIt();
        }
        foreach (var mechanic in _meachanics)
        {
            mechanic.StartIt();
        }
        foreach (var ui in _UI)
        {
            ui.StartIt();
        }
    }

    private void FixedUpdate()
    {
        foreach(var physic in _physics)
        {
            physic.FixedUpdateIt();
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (var singelton in _singelton)
        {
            singelton.UpdateIt(Time.deltaTime);
        }
        foreach (var physic in _physics)
        {
            physic.UpdateIt(Time.deltaTime);
        }
        foreach (var mechanic in _meachanics)
        {
            if (mechanic.gameObject.activeInHierarchy||!_pauseOnlyMechanics)
            {
                mechanic.UpdateIt(Time.deltaTime);
            }
        }
        foreach (var ui in _UI)
        {
            ui.UpdateIt(Time.deltaTime);
        }
    }

    private void LateUpdate()
    {
        foreach (var singelton in _singelton)
        {
            singelton.LateUpdateIt();
        }
        foreach (var physic in _physics)
        {
            physic.LateUpdateIt();
        }
        foreach (var mechanic in _meachanics)
        {
            mechanic.LateUpdateIt();
        }
        foreach (var ui in _UI)
        {
            ui.LateUpdateIt();
        }
    }

    public void RegisterGameBehaviour(GameBehaviour gameBehaviour)
    {
        switch (gameBehaviour.Type)
        {
            case GameScriptType.Singelton:
                _singelton.Add(gameBehaviour);
                break;
            case GameScriptType.Physics:
                _physics.Add(gameBehaviour);
                break;
            case GameScriptType.Mechanics:
                _meachanics.Add(gameBehaviour);
                break;
            case GameScriptType.UIAndAnimations:
                _UI.Add(gameBehaviour);
                break;
        }
    }
}
