using UnityEngine;
using UnityEngine.UI;
public class EnergyBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private EnergyController energy;

    private void OnEnable()
    {
        if (energy != null)
        energy.OnEnergyChanged += UpdateEnergyBar;
        UpdateEnergyBar(energy.Current, energy.Max);
    }

    void OnDisable()
    {
        if (energy != null) { return; }
        energy.OnEnergyChanged -= UpdateEnergyBar;
    }

    void UpdateEnergyBar(float currentEnergy, float maxEnergy)
    {
        slider.value = maxEnergy > 0 ? currentEnergy / maxEnergy : 0f;
    }


}
