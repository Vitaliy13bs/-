using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class RuntimeStats : IDamageable
{
    public FigurineConfig Config {  get; private set; }

    [Header("Runtime Hp")]
    public int MaxHp => Config.BaseHp + addHp;
    public int addHp;
    public int battleHp;
    
    [Header("Runtime Attack")]
    public int MaxAttack => Config.BaseStrenth + addAttack;
    public int battleAttack;
    public int addAttack;
    public int addAttackBattle;
    
    [Header("XP game")]
    public int currentLv = 1;
    private int currentXP = 0;
    public int xpToNextLevel;


    public enum TeamType
    {
        Player,
        Enemy
    }

    public TeamType Team;

    public event Action<RuntimeStats> OnStatsChanged;
    public event Action<RuntimeStats> OnFigurineDied;

    public RuntimeStats(FigurineConfig config)
    {
        Config = config;

        Debug.Log($"Создан RuntimeStats для {Config}. MaxHp: {MaxHp}, addHp: {addHp}");

        battleHp = MaxHp;
        battleAttack = MaxAttack;
    }

    public void AddAttackBuff()
    {
        addAttackBattle += Config.BaseStrenth / 2;
        OnStatsChanged?.Invoke(this);
    }
    public void TakeDamage(int damageAmount)
    {
        battleHp -= damageAmount;
        if (battleHp <= 0)
        {
            battleHp = 0;
            Die();
        }
        OnStatsChanged?.Invoke(this);

    }

    public void Die()
    {
        OnFigurineDied?.Invoke(this);
    }

    public void ClearBuffs()
    {
        addAttackBattle = 0;
        OnStatsChanged?.Invoke(this);
    }

    public void AddXpAfterGame(int rewardXp)
    {
        currentXP += rewardXp;
        battleHp = MaxHp;
    }

    public bool TryLevelUp()
    {
        if (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            currentLv++;
            xpToNextLevel = currentLv * 10;
            return true;
        }
        else         
        {
            Debug.Log($"Текущий XP: {currentXP}/{xpToNextLevel} для уровня {currentLv}");
            return false;
        }
    }

    public void UpgradeStats(int index)
    {
        Debug.Log($"Увеличение статов для {Config} по индексу {index}");
        switch (index)
        {           
            case 0:
                addHp += 6;
                battleHp = MaxHp;
                break;
            case 1:
                addAttack += 1;
                battleAttack = MaxAttack;
                break;
        }
        Debug.Log($"Теперь текущее хп {Config} = {addHp}");
    }

}



