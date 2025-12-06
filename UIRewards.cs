using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System;

public class UIRewards : MonoBehaviour
{
    [SerializeField] private GameObject panelRewards;
    [SerializeField] private Button[] buttonsRewards;
    public static event Action<int> OnRewardSelected;

    private void OnEnable()
    {
        XpRewards.OnUpgradeLevel += ShowUpgrade;
    }

    private void OnDisable()
    {
        XpRewards.OnUpgradeLevel -= ShowUpgrade;
    }

    private void ShowUpgrade(bool amount)
    {        
        panelRewards.gameObject.SetActive(amount);
    }

    public void RewardButtonClick(int index)
    {
        OnRewardSelected?.Invoke(index);
        panelRewards.gameObject.SetActive(false);
    }

}
