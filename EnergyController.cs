using UnityEngine;
using System;




public class EnergyController : MonoBehaviour
{
    public event Action<float, float> OnEnergyChanged;

    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyRegenRate = 5f;

    private bool _isActive;

    public float Max => maxEnergy;
    public float Current { get; private set; }

    private void OnEnable()
    {
        BattleManager.OnGameActive += GameChange;
    }

    private void OnDisable()
    {
        BattleManager.OnGameActive -= GameChange;
    }
    private void Update()
    {
       if (!_isActive) return;

        if (Current < Max)
        {
            Current = Mathf.Min(Max, Current + energyRegenRate * Time.deltaTime);
            OnEnergyChanged?.Invoke(Current, Max);

        }
    }
    public bool CanSpend(float amount)
    {
        return Current >= amount;
    }

    public bool Spend(float amount)
    {
        if (!CanSpend(amount)) return false;
        Current -= amount;
        OnEnergyChanged?.Invoke(Current, Max);
        Debug.Log($"”шло энергии: {amount}, осталось энергии: {Current}");
        return true;
             
    }
    
    public void AddEnergy(float amount)
    {
        Current = Mathf.Min(Current + amount, 0f, Max);
        OnEnergyChanged?.Invoke(Current, Max);
    }

    public void ResetEnergy()
    {
        Current = 0f;
        OnEnergyChanged?.Invoke(Current, Max);
    }

    private void GameChange(bool isActive)
    {
        _isActive = isActive;
        Current = 0f;
        OnEnergyChanged?.Invoke(Current, Max);
    }


}

    
    

