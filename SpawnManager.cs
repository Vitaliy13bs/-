using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static RuntimeStats;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<Transform> playerSpawnPoints;
    [SerializeField] private List<Transform> enemySpawnPoints;

    private List<RuntimeStats> _playerSpawnedFigurines = new List<RuntimeStats>();

    private List<RuntimeStats> _enemySpawnedFigurines = new List<RuntimeStats>();
    
    private List<GameObject> _allSpawnedFigurines = new List<GameObject>();

    [SerializeField] private BattleManager battle;

    private int _currentSpawnIndex = 0;


    public void SpawnFigurines(List<RuntimeStats> team)
    {
        _playerSpawnedFigurines.Clear();
        _enemySpawnedFigurines.Clear();
        _allSpawnedFigurines.Clear();
        _currentSpawnIndex = 0;

        foreach (var figurine in team)
        {
            GameObject playerNewFigurine = Instantiate(figurine.Config.Prefab, GetSpawnPosition(playerSpawnPoints), playerSpawnPoints[_currentSpawnIndex].rotation);
            GameObject enemyNewFigurine = Instantiate(figurine.Config.Prefab, GetSpawnPosition(enemySpawnPoints), enemySpawnPoints[_currentSpawnIndex].rotation);            
            
            playerNewFigurine.GetComponent<BattleUnit>().Init(figurine);
            figurine.Team = TeamType.Player;
            battle.RegisterUnit(figurine, playerNewFigurine.GetComponent<BattleUnit>());
            _allSpawnedFigurines.Add(playerNewFigurine);

            
            var enemyStats = new RuntimeStats(figurine.Config);
            enemyStats.Team = TeamType.Enemy;
            enemyNewFigurine.GetComponent<BattleUnit>().Init(enemyStats);
            battle.RegisterUnit(enemyStats, enemyNewFigurine.GetComponent<BattleUnit>());
            _allSpawnedFigurines.Add(enemyNewFigurine);


            _playerSpawnedFigurines.Add(figurine);

            _enemySpawnedFigurines.Add(enemyStats);
            
            _currentSpawnIndex++;           
        }
        battle.InitTeam(_playerSpawnedFigurines, _enemySpawnedFigurines, _allSpawnedFigurines);

    }
    private Vector3 GetSpawnPosition(List<Transform> posToSpawn)
    {
        Debug.Log(_currentSpawnIndex);
        
        return new Vector3(posToSpawn[_currentSpawnIndex].position.x, posToSpawn[_currentSpawnIndex].position.y, posToSpawn[_currentSpawnIndex].position.z);
        
    }

}
