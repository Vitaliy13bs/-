using NUnit.Framework;
using System.Linq;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using System.Collections.Generic;
using System;

public class AbilityController : MonoBehaviour
{
    private EnergyController playerEnergy;
    private RuntimeStats _currentPlayerTarget;
    private RuntimeStats _currentEnemyTarget;

    [SerializeField] private BattleManager battle;

    private List<RuntimeStats> targets = new List<RuntimeStats>(); 

    public static event Action<RuntimeStats, RuntimeStats> OnAbilityUsed;
    

    private void Awake()
    {
        if (playerEnergy == null)
        {
            playerEnergy = FindObjectsByType<EnergyController>(FindObjectsSortMode.None).FirstOrDefault(ec => ec.gameObject.CompareTag("Player"));
        }
    }



    private void OnEnable()
    {
        TargetController.OnTargetChanged += SetTarget;
        UIBattle.OnAbilityUsed += UseAbility;
        BattleManager.OnEnemyDead += ChangeTargetEnemy;
    }

    private void OnDisable()
    {
        TargetController.OnTargetChanged -= SetTarget;
        UIBattle.OnAbilityUsed -= UseAbility;
        BattleManager.OnEnemyDead -= ChangeTargetEnemy;
    }

    public void UseAbility(int index)
    {
        AbilityConfigs[] abilities =
            {
                _currentPlayerTarget.Config.ability1,
                _currentPlayerTarget.Config.ability2,
                _currentPlayerTarget.Config.ability3
            };

        AbilityConfigs chosenAbility = abilities[index];
        Debug.Log(chosenAbility);
        Debug.Log(abilities[index]);
        if (playerEnergy.Spend(chosenAbility.costEnergy))
        {
            
            if (chosenAbility.isHeal)
            {
                Debug.Log($"абилка: {chosenAbility} вызвала хил");
            }
            
            if (chosenAbility.isBuff)
            {
                foreach (var item in targets)
                {
                    item.AddAttackBuff();
                }
            }
        
            if (chosenAbility.isAttack)
            {
                battle.UseAttack(_currentPlayerTarget, _currentEnemyTarget);
            }
        
        }
    }

    private void SetTarget(RuntimeStats config)
    {
        _currentPlayerTarget = config;
    }

    public void Init(List<RuntimeStats> stats, RuntimeStats _enemySpawnedFigurines)
    {
        targets = stats;
        _currentEnemyTarget = _enemySpawnedFigurines;
    }

    public void ChangeTargetEnemy(RuntimeStats newEnemy)
    {
        _currentEnemyTarget = newEnemy;
        Debug.Log($"Цель изменена на {_currentEnemyTarget.Config}");
    }

}
