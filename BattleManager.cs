using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Playables;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private TargetController target;
    [SerializeField] private AbilityController ability;
    [SerializeField] private EnemyAI enemy;
    [SerializeField] private UIBattle uiBattle;

    public int _initTeamCalls = 0;

    private List<RuntimeStats> _playerSpawnedFigurines = new List<RuntimeStats>();
    private List<RuntimeStats> _enemySpawnedFigurines = new List<RuntimeStats>();
    private List<GameObject> _allSpawnedFigurines = new List<GameObject>();

    public static event Action<bool> OnGameActive;
    
    public static event Action OnGameStarted;
    public static event Action OnGameEndEvent;

    public static event Action<List<RuntimeStats>> OnPlayerWin;

    public static event Action<RuntimeStats> OnEnemyDead;
    public static event Action<RuntimeStats> OnPlayerDead;
    public static event Action<RuntimeStats> OnActiveChanged;



    private List<RuntimeStats> _teamFigurines = new List<RuntimeStats>();

    private Dictionary<RuntimeStats, BattleUnit> _unitsByStats = new Dictionary<RuntimeStats, BattleUnit>();

    private void OnEnable()
    {
        CameraController.OnGameIntroEnd += EndIntro;
    }
    private void OnDisable()
    {
        CameraController.OnGameIntroEnd -= EndIntro;
    }

    public void Init(List<RuntimeStats> teamFigurines)
    {
        _teamFigurines = teamFigurines;
        spawnManager.SpawnFigurines(_teamFigurines);
    }

    public void InitTeam(List<RuntimeStats> teamPlayer, List<RuntimeStats> teamEnemy, List<GameObject> figurines)
    {
        _playerSpawnedFigurines = teamPlayer;
        _enemySpawnedFigurines = teamEnemy;
        _allSpawnedFigurines = figurines;

        uiBattle.Init(teamPlayer, teamEnemy);
        ability.Init(teamPlayer, teamEnemy[0]);
        enemy.Init(teamEnemy, teamPlayer);
        target.Init(teamPlayer);

        SubscriptionDeath(teamPlayer, teamEnemy);

        StartIntro();
    }
    private void OnFigurineDied(RuntimeStats dead)
    {


        if (dead.Team == RuntimeStats.TeamType.Enemy)
        {
            _enemySpawnedFigurines.Remove(dead);
            if (_enemySpawnedFigurines.Count != 0)
            {
                OnEnemyDead?.Invoke(_enemySpawnedFigurines[0]);
                OnActiveChanged?.Invoke(dead);
            }
        }
        else if (dead.Team == RuntimeStats.TeamType.Player)
        {
            _playerSpawnedFigurines.Remove(dead);
            if (_playerSpawnedFigurines.Count != 0)
            {
                OnPlayerDead?.Invoke(_playerSpawnedFigurines[0]);
            }

        }
        
        if (_playerSpawnedFigurines.Count == 0)
        {

        }
        else if (_enemySpawnedFigurines.Count == 0)
        {
            OnPlayerWin?.Invoke(_playerSpawnedFigurines);
        }

        if (_enemySpawnedFigurines.Count == 0 || _playerSpawnedFigurines.Count == 0)
        {
            ClearFigurine();
            OnGameEndEvent?.Invoke();
            OnGameActive.Invoke(false);
            return;
        }
        var deadUnit = GetUnit(dead);
        deadUnit.Die();

    }

    public void RegisterUnit(RuntimeStats stats, BattleUnit unit)
    {
        if (!_unitsByStats.ContainsKey(stats))
        {
            _unitsByStats.Add(stats, unit);
        }
    }

    public BattleUnit GetUnit(RuntimeStats stats)
    {
        if (_unitsByStats.TryGetValue(stats, out BattleUnit unit))
        {
            return unit;
        }
        return null;
    }

    public void UseAttack(RuntimeStats attacker, RuntimeStats target)
    {
        OnGameActive.Invoke(false);

        BattleUnit attackerUnit = GetUnit(attacker);
        BattleUnit targetUnit = GetUnit(target);

        attackerUnit.PlayAttack();
        StartCoroutine(UnlockAfterDelay(1.0f));

        int damageAmount = attacker.battleAttack;
        
        target.TakeDamage(damageAmount);
        targetUnit.PlayHit();

        OnGameActive.Invoke(true);


    }

    private IEnumerator UnlockAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
    }

    private void StartIntro()
    {
        OnGameActive.Invoke(false);
        OnGameStarted?.Invoke();

    }

    private void EndIntro()
    {
        OnGameActive.Invoke(true); 
        
    }

    private void SubscriptionDeath(List<RuntimeStats> playerTeam, List<RuntimeStats> enemyTeam)
    {
        foreach (var figurine in playerTeam)
        {
            figurine.OnFigurineDied += OnFigurineDied;
        }

        foreach (var figurine in enemyTeam)
        {
            figurine.OnFigurineDied += OnFigurineDied;
        }
    }

    private void ClearFigurine()
    {
        Debug.Log("Очистка фигурок, всего их: " + _allSpawnedFigurines.Count);
        foreach (var figurine in _allSpawnedFigurines)
        {
            Destroy(figurine);
        }
        _allSpawnedFigurines.Clear();

    }

}
