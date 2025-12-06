using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChacterUI : MonoBehaviour
{
    [Header("UI battle figurine")]
    [SerializeField] private Button[] buttonsFigurine;
    [SerializeField] private Button[] buttonsAbility;
    [SerializeField] private TextMeshProUGUI[] damageTextAbility;
    [SerializeField] private TextMeshProUGUI hpTextFigurine;
    [SerializeField] private GameObject allUI;

    private int selectedFigurineIndex;

    private RuntimeStats _stats;

    public void Bind(List<RuntimeStats> stats)
    {
        
        _stats = stats[0];
        selectedFigurineIndex = 0;
        foreach (var s in stats)
        {
            s.OnStatsChanged += OnStatsChanged;
        }


        ChangeUI(_stats);
    }

    private void ChangeUI(RuntimeStats _current)
    {
        _stats = _current;
        buttonsAbility[0].GetComponent<Image>().sprite = _stats.Config.ability1.abilityIcon;
        buttonsAbility[1].GetComponent<Image>().sprite = _stats.Config.ability2.abilityIcon;
        buttonsAbility[2].GetComponent<Image>().sprite = _stats.Config.ability3.abilityIcon;


        hpTextFigurine.text = _stats.battleHp.ToString();

        AllTextOf();
        var abilities = new[] { _stats.Config.ability1, _stats.Config.ability2, _stats.Config.ability3 };

        for (int i = 0; i < abilities.Length; i++)
        {
            if (abilities[i].isAttack)
            {
                damageTextAbility[i].gameObject.SetActive(true);
                damageTextAbility[i].text = Mathf.RoundToInt(_stats.battleAttack * abilities[i].damageMultiplier).ToString();
            }
        }
    }


    private void OnStatsChanged(RuntimeStats changedStats)
    {
        if (changedStats == _stats)
            ChangeUI(changedStats);
    }

    private void AllTextOf()
    {
        foreach (var textDamage in damageTextAbility)
        {
            textDamage.gameObject.SetActive(false);
        }
    }

    public void SetCurrent(RuntimeStats current)
    {
        _stats = current;
        ChangeUI(_stats);
    }

    private void OffUIEndGame(List<RuntimeStats> stats)
    {
        foreach (var figurine in stats)
        {
            buttonsFigurine[selectedFigurineIndex].gameObject.SetActive(true);
        }
    }

    public void ChangeCurrentAfterDeath(RuntimeStats deadStats)
    {
        if (deadStats == _stats)
        {
            for (int i = 0; i < buttonsFigurine.Length; i++)
            {
                var button = buttonsFigurine[i];
                var figurineButton = button.GetComponent<FigurineButton>();
                if (figurineButton.runtimeStats != deadStats && figurineButton.runtimeStats.battleHp > 0)
                {
                    SetCurrent(figurineButton.runtimeStats);
                    break;
                }
            }
        }
    }

    public void ChangeActiveUI(bool isActive)
    {       
        allUI.SetActive(isActive);                
    }

}
