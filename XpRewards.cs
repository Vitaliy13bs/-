using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class XpRewards : MonoBehaviour
{
    public static event Action<bool> OnUpgradeLevel;
    private List<RuntimeStats> figurtineUpgrade = new List<RuntimeStats>();
    public static event Action OnRewardEnd;

    private void OnEnable()
    {
        BattleManager.OnPlayerWin += GameEnd;
        UIRewards.OnRewardSelected += RewardSelected;
    }

    private void OnDisable()
    {
        BattleManager.OnPlayerWin -= GameEnd;
        UIRewards.OnRewardSelected -= RewardSelected;
    }

    private void GameEnd(List<RuntimeStats> playerFigurine)
    {
        figurtineUpgrade.Clear();
        foreach (var figurine in playerFigurine)
        {
            figurine.AddXpAfterGame(10);
            if (figurine.TryLevelUp())
            {
                figurtineUpgrade.Add(figurine);
            }
        }
        
        Debug.Log(figurtineUpgrade.Count);
        bool hasUpgrades = figurtineUpgrade.Count > 0;
        if (hasUpgrades == false) { OnRewardEnd?.Invoke(); }
        OnUpgradeLevel?.Invoke(hasUpgrades);

    }

    private void RewardSelected(int index)
    {
        foreach (var figurine in figurtineUpgrade)
        {
            figurine.UpgradeStats(index);
        }
        OnRewardEnd?.Invoke();

    }


}
