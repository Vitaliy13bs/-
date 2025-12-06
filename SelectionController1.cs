using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SelectionController : MonoBehaviour
{
    public event Action<RuntimeStats> OnFigurineSelected;
    private List<RuntimeStats> teamFigurine = new List<RuntimeStats>();
    private List<RuntimeStats> allPlayerFigurine = new List<RuntimeStats>();
    public static event Action<RuntimeStats> OnTeamUpdated;
    public static event Action<RuntimeStats> onTeamCleared;

    [SerializeField] private MoneyManager _money;



    private RuntimeStats _stats;

    private int MaxTeamSize = 2;

    public int TeamCount => teamFigurine.Count;
    public bool CanPlay => teamFigurine.Count >= 1;

    public bool CanAddFigurine => teamFigurine.Count < MaxTeamSize;

    // ћетод который передает выбранную фигуренес в currentConfig и вызывает событие OnFigurineSelected
    
    public void ClickedFigurine(RuntimeStats stats)
    { 
        _stats = null;
        foreach (var fig in allPlayerFigurine)
        {
            if (fig == stats)
            {                
                OnFigurineSelected?.Invoke(fig);
                _stats = fig;
                Debug.Log(_stats.Config.Name);
                return;
            }
        }
    }

    // ћетод обработки нажатий кнопок UI
    
    

    // ћетод добавлени€ текущей фигуренес в список teamFigurine с проверками на дубликаты и максимальный размер команды
    public bool AddListFigurine()
    {
        if (!teamFigurine.Contains(_stats) && CanAddFigurine)
        {
            teamFigurine.Add(_stats);
            OnTeamUpdated?.Invoke(_stats);
            Debug.Log($"‘игурка {_stats.Config.Name} добавлена. “екуща€ выбранна€: {teamFigurine.Count}");
            return true;
        }
        else
        {
            Debug.Log("ƒостигнуто максимальное количество фигурок в команде.");
            return false;
        }                      
    }

    public void RemoveListFigurine()
    {
        teamFigurine.Remove(_stats);
        onTeamCleared.Invoke(_stats);
        Debug.Log($"‘игурка {_stats.Config.Name} удалена. “екуща€ выбранна€: {teamFigurine.Count}");
    }

    public void AddFigurineToList(RuntimeStats figurineStats)
    {
        allPlayerFigurine.Add(figurineStats);
    }

    public List<RuntimeStats> GetOwned()
    {
        return allPlayerFigurine;
    }

    public void SellFigurine(RuntimeStats figurineStats)
    {
        int priceSell = figurineStats.Config.Cost / 2;
        allPlayerFigurine.Remove(figurineStats);
        _money.AddMoney(priceSell);

        teamFigurine.Remove(figurineStats);
        onTeamCleared.Invoke(figurineStats);
    }


}



