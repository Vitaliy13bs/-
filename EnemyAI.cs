using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private EnergyController energyEnemy;
    private List<RuntimeStats> _enemySpawnedFigurines = new List<RuntimeStats>();
    private RuntimeStats targetPlayer;
    private RuntimeStats targetEnemy;
    private bool _isActive;
    public static event Action<RuntimeStats> OnEnemyFigurineChanged;
    private Coroutine _aiCoroutine;

    private void OnEnable()
    {
        TargetController.OnTargetChanged += ChangePlayerFigurine;
        BattleManager.OnGameActive += CanStartGameAI;
        BattleManager.OnEnemyDead += ChangeEnemyFigurine;
    }

    private void OnDisable()
    {
        TargetController.OnTargetChanged -= ChangePlayerFigurine;
        BattleManager.OnGameActive -= CanStartGameAI;
        BattleManager.OnEnemyDead -= ChangeEnemyFigurine;
    }


    public void Init(List<RuntimeStats> teamEnemy, List<RuntimeStats> teamPlayer)
    {
        _enemySpawnedFigurines = teamEnemy;
        targetPlayer = teamPlayer[0];
        targetEnemy = teamEnemy[0];
        Debug.Log($"Игрок: {teamPlayer[0]}, враг: {teamEnemy[0]}");

    }

    private void Awake()
    {
        energyEnemy = FindObjectsByType<EnergyController>(FindObjectsSortMode.None).FirstOrDefault(ec => ec.gameObject.CompareTag("Enemy"));
    }


    private IEnumerator GameAI()
    {
        while (_isActive)
        {
            AbilityConfigs[] abilities =
            {
                targetEnemy.Config.ability1,
                targetEnemy.Config.ability2,
                targetEnemy.Config.ability3
            };
            int randomIndex = Random.Range(0, abilities.Length);
            

            AbilityConfigs chosenAbility = abilities[randomIndex];

            if (energyEnemy.Spend(chosenAbility.costEnergy))
            {
                Debug.Log($"Враг попытался использовать {randomIndex} способность у него вышло");
                AbilityEffect(chosenAbility);
            }
            else
            {
                Debug.Log($"Враг попытался использовать {randomIndex} способность но у него не вышло");
            }
            yield return new WaitForSeconds(5);
        }               
    }


    private void AbilityEffect(AbilityConfigs chosenAbility)
    {
        if (chosenAbility.isHeal)
        {
            Debug.Log($"абилка: {chosenAbility} вызвала хил");
        }

        if (chosenAbility.isBuff)
        {
            foreach (var item in _enemySpawnedFigurines)
            {
                item.AddAttackBuff();
            }
        }

        if (chosenAbility.isAttack)
        {
            targetPlayer.TakeDamage(targetEnemy.battleAttack);
            Debug.Log($"абилка: {chosenAbility} вызвала атака");
            foreach (var figurine in _enemySpawnedFigurines)
            {
                figurine.AddAttackBuff();
            }
        }
    }


   

    private void ChangePlayerFigurine(RuntimeStats newTargetPlayer)
    {
        targetPlayer = newTargetPlayer;
    }

    private void CanStartGameAI(bool isActive)
    {
        if (isActive)
        {
            if (_aiCoroutine == null)
            {
                _isActive = true;
                _aiCoroutine = StartCoroutine(GameAI());
            }
        }
        else
        {
            isActive = false;

            if (_aiCoroutine != null)
            {
                StopCoroutine(_aiCoroutine);
                _aiCoroutine = null;
            }
        }
    }

    public void ChangeEnemyFigurine(RuntimeStats newTargetEnemy)
    {
        targetEnemy = newTargetEnemy;
        OnEnemyFigurineChanged?.Invoke(newTargetEnemy);
    }
}
