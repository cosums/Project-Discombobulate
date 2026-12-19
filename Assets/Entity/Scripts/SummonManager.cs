using System;
using UnityEngine;

public class SummonManager : MonoBehaviour
{
    public static event Action OnSummonStart;
    
    private const float SummonDelay = 2f;
    private bool _trySummon;
    private float _summonTime;

    public void OnEnable()
    {
        SaltMaster.OnSaltPlaced += HandleSaltPlace;
        GameManager.OnStateEntered += HandleStateEntered;
    }

    public void OnDisable()
    {
        SaltMaster.OnSaltPlaced -= HandleSaltPlace;
        GameManager.OnStateEntered -= HandleStateEntered;
        _trySummon = false;
    }

    public void Update()
    {
        if (_trySummon && GameManager.Instance.CurrentState == GameState.Playing && Time.time >= _summonTime)
        {
            _trySummon = false;
            OnSummonStart?.Invoke();
        }
    }

    private void HandleSaltPlace(Vector3 p)
    {
        if (GameManager.Instance.CurrentState != GameState.Playing) return;

        transform.position = p;
        _summonTime = Time.time + SummonDelay;
        _trySummon = true;
    }

    private void HandleStateEntered(GameState state)
    {
        if (state != GameState.Playing && state != GameState.Paused)
        {
            _trySummon = false;
        }
    }
}
