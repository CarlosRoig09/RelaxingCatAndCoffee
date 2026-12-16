using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using personalLibrary;
using UnityEngine.UI;
using TimerSystem;
using Utilities.Managers.PauseSystem;
using System.Runtime.InteropServices;

public class CatForce : GameBehaviour, IPausable
{
    private EnumLibrary.CatForceState _state;
    private EnumLibrary.CatForceState _stateBeforePause;
    private SpriteRenderer _spriteRenderer;
    private Color _baseColor;
    private bool _startedTimer;

    private Vector3 _intialScale;
    public float MaxForce { private get; set ;}
    public delegate void IFinishedTheAttack();
    public event IFinishedTheAttack OnFinishedTheAttack;
    public float AmountToScaleX;
    public float AmountToScaleY;
    public float MaxScaleX;
    public float WaitTimeTillDestroy;
    public float WaitBlossomTime;
    public float MinVectorDistance;
    public float MediumVectorDistance;
    public float MaxVectorDistance;
    public float MaxStrenght;
    public float MediumStrenght;
    public float BeforeMinStrenght;
    public float MinStrenght;
    [SerializeField]
    private AnimationCurve strenghtByDistanceEvaluate;

    // Start is called before the first frame update

    protected override void StartBehaviour()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        OnFinishedTheAttack += GameObjectLibrary.Instance.CatBehaivourScript.WaitTillAtackFinish;
        _intialScale = transform.localScale;
        _baseColor = _spriteRenderer.color;
        gameObject.SetActive(false);
    }

    public void StartExpand()
    {
        gameObject.SetActive(true);
        _state = EnumLibrary.CatForceState.Expand;
        _startedTimer = false;
        transform.localScale = _intialScale;
        _spriteRenderer.color = _baseColor;
        Debug.DrawLine(transform.position, Vector2.right * MinVectorDistance, Color.white, 100);
        Debug.DrawLine(transform.position, Vector2.right * MediumVectorDistance, Color.red, 100);
        Debug.DrawLine(transform.position, Vector2.right * MaxVectorDistance, Color.black, 100);
    }

    protected override void UpdateBehaviour(float deltaTime)
    {
        switch (_state)
        {
            case EnumLibrary.CatForceState.Expand:
                Expand();
                break;
            case EnumLibrary.CatForceState.Pause:
                break;
            case EnumLibrary.CatForceState.Destroy:
                Destroy();
                break;

        }
    }

    private void Expand()
    {
        if (transform.localScale.x < MaxScaleX)
        {
            transform.localScale = new Vector3(transform.localScale.x + AmountToScaleX, transform.localScale.y + AmountToScaleY);
        }
        
        else 
        {
            if (!_startedTimer)
            {
                _startedTimer = true;
                TimerManager.Instance.CreateTimer(WaitTimeTillDestroy, onTimerComplete: () =>
                {
                    _state = EnumLibrary.CatForceState.Destroy;
                    _startedTimer = false;
                });
            }
        }
    }

    private void Destroy()
    {
        _spriteRenderer.color = new Color(_spriteRenderer.color.r, _spriteRenderer.color.g, _spriteRenderer.color.b, _spriteRenderer.color.a - 0.1f);
        transform.localScale = new Vector3(transform.localScale.x + 0.1f * Time.deltaTime, transform.localScale.y + 0.06f*Time.deltaTime);
        if (_spriteRenderer.color.a <= 0)
        {
            gameObject.SetActive(false);
            OnFinishedTheAttack();
        }
    }

    //See the distance between the center and the object and give a direction and force depending of the resultant vector.

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<BlossomBehaivour>(out var blossomBehaivour))
        {
            Vector3 direction = blossomBehaivour.transform.position - transform.position;
            blossomBehaivour.StopMovement(WaitBlossomTime);
            float directionMagnitude = direction.magnitude; /*Mathf.Sqrt(Mathf.Pow(blossomBehaivour.transform.position.x - transform.position.x, 2) + Mathf.Pow(blossomBehaivour.transform.position.y - transform.position.y, 2))*/;
            float potencia;
            if (directionMagnitude < MinVectorDistance)
                potencia = MaxStrenght;
            else if (directionMagnitude > MinVectorDistance && directionMagnitude < MediumVectorDistance)
                potencia = MediumStrenght;
            else if (directionMagnitude > MediumVectorDistance && directionMagnitude < MediumVectorDistance)
                potencia = BeforeMinStrenght;
            else
                potencia = MinStrenght;
            float distanceDifference = Mathf.Clamp(directionMagnitude, MinVectorDistance, MaxVectorDistance);
            float distanceEvaluate = strenghtByDistanceEvaluate.Evaluate(distanceDifference);
            Vector3 directionNormalized = direction.normalized; 
            var force = MaxForce * distanceEvaluate * directionNormalized;
            blossomBehaivour.Rb2D.AddForce(force);
            blossomBehaivour.ChangeLayersCoroutine();
        }
    }

    public void OnPause()
    {
        _stateBeforePause = _state;
        _state = EnumLibrary.CatForceState.Pause;
    }

    public void OnResume()
    {
        _state = _stateBeforePause;
    }

    private void OnEnable()
    {
        PauseManager.Instance.RegisterPausable(this);
    }

    private void OnDisable()
    {
        PauseManager.Instance?.UnregisterPausable(this);
    }

    public GameScriptType GameScriptType()
    {
       return Type;
    }
}
