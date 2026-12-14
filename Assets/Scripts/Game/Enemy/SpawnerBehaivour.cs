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
    private Timer _spawnTimer;
    private float _maxSpawnTime = 5f;

    private float _startSpecialBlossomSpawnRate;
    private float _specialBlossomSpawnRateMod = 10f;
    [SerializeField]
    private ObjectPoolSO specialBlossomPool;
    private float _randomTimeDelay = 0.5f;
    private const float MIN_POSIBLE_TIME = 1f;

    private IDifficultyData _difficultyData;
    // Start is called before the first frame update
    protected override void StartBehaviour()
    {
        _maxTime = 0;
        _maxSpawnTime = LevelManager.Instance.CurrentDifficulty.GetMaxBlossomSpawnTime();
        _difficultyData = LevelManager.Instance.CurrentDifficulty;

        _randomTimeDelay = _difficultyData.GetBlossomRandomSpawnTimeDelay();
        _specialBlossomSpawnRateMod = _difficultyData.GetSpecialBlossomSpawnRateMod();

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
        float maxExtraSpeedY = _difficultyData.GetBlossomExtraSpeedUpByPercentage(blossomBehaivour.BaseSpeedY);
        blossomBehaivour.MaxSpeedY = blossomBehaivour.BaseSpeedY - (maxExtraSpeedY - maxExtraSpeedY * puntuationEvaluate);
        specialBlossomPool.spawnRate = _startSpecialBlossomSpawnRate + (_specialBlossomSpawnRateMod - _specialBlossomSpawnRateMod * puntuationEvaluate);

        _maxTime = _maxSpawnTime * puntuationEvaluate;
        _maxTime += Random.Range(-_randomTimeDelay, _randomTimeDelay);
        _maxTime = Mathf.Clamp(_maxTime, MIN_POSIBLE_TIME, _maxSpawnTime);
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
