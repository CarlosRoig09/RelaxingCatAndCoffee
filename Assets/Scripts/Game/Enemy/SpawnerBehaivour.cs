using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using personalLibrary;
using TimerSystem;
using Utilities;

public class SpawnerBehaivour : GameBehaviour
{
    [SerializeField]
    private GameObject[] _spawnPoints;
    private float _maxTime;

    [SerializeField]
    private float speedUpY = 0.2f;
    private Timer _spawnTimer;
    [SerializeField]
    private float maxSpawnTime = 5f;
    [SerializeField]
    private float maxExtraSpeedY = 0.5f;
    private float _startSpecialBlossomSpawnRate;
    [SerializeField]
    private float specialBlossomSpawnRateMod = 10f;
    [SerializeField]
    private ObjectPoolSO specialBlossomPool;
    [SerializeField]
    private float randomTimeDelay = 0.5f;
    private const float MIN_POSIBLE_TIME = 1f;
    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        _maxTime = 0;
        _startSpecialBlossomSpawnRate = specialBlossomPool.spawnRate;
    }

    // Update is called once per frame
    protected override void UpdateBehaviour(float deltaTime)
    {
        if (_spawnTimer == null)
        {
            _spawnTimer = TimerManager.Instance.CreateTimer(_maxTime, onTimerComplete: () =>
            {
                SpawnBlossom();
                _spawnTimer = null;
            });
        }
    }
    private void SpawnBlossom()
    {
        BlossomBehaivour blossomBehaivour = ObjectPoolManager.Instance.GiveAPooledObjectFromARandomList<BlossomBehaivour>(RandomSpawnPosition());
        if (blossomBehaivour == null)
            return;
        float puntuationEvaluate = LevelManager.Instance.CurrentPuntuationCurve();
        blossomBehaivour.MaxSpeedY = blossomBehaivour.BaseSpeedY - (maxExtraSpeedY - maxExtraSpeedY * puntuationEvaluate);
        specialBlossomPool.spawnRate = _startSpecialBlossomSpawnRate + (specialBlossomSpawnRateMod - specialBlossomSpawnRateMod * puntuationEvaluate);

        _maxTime = maxSpawnTime * puntuationEvaluate;
        _maxTime += Random.Range(-randomTimeDelay, randomTimeDelay);
        _maxTime = Mathf.Clamp(_maxTime, MIN_POSIBLE_TIME, maxSpawnTime);
        Debug.Log("Max Time: " + _maxTime + " PuntuationEvaluate : " + puntuationEvaluate);
    }

    private Vector2? RandomSpawnPosition()
    {
        return new Vector3(Random.Range(_spawnPoints[0].transform.position.x, _spawnPoints[1].transform.position.x), _spawnPoints[0].transform.position.y);
    }

    private void OnDisable()
    {
        specialBlossomPool.spawnRate = _startSpecialBlossomSpawnRate;
    }
}
