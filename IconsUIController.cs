using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IconsUIController : MonoBehaviour
{
    [SerializeField] private Button frontIcon;
    [SerializeField] private Button backIcon;
    [SerializeField] private bool isPlayerTeam;

    private RuntimeStats _active;
    private RuntimeStats _reserve;

    public static event Action<RuntimeStats> OnPlayerChanged;
    public static event Action<RuntimeStats> OnEnemyChanged;

    private void OnEnable()
    {
        BattleManager.OnGameEndEvent += RestartIcons;
    }

    private void OnDisable()
    {
        BattleManager.OnGameEndEvent -= RestartIcons;
    }


    public void Init(List<RuntimeStats> team)
    {
        _active = team[0];
        Debug.Log($"IconsUIController: Активная фигура: {_active.Config.Name}");
        frontIcon.image.sprite = _active.Config.Icon;
        frontIcon.gameObject.SetActive(true);

        if (team.Count > 1)
        {
            _reserve = team[1];
            backIcon.gameObject.SetActive(true);
            backIcon.image.sprite = _reserve.Config.Icon;
        }

        InvokeChannged(_active);
    }

    public void SwapIcons()
    {
        var temp = _active;
        _active = _reserve;
        _reserve = temp;

        frontIcon.image.sprite = _active.Config.Icon;
        backIcon.image.sprite = _reserve.Config.Icon;

        InvokeChannged(_active);
        Debug.Log($"IconsUIController: Поменяли иконки местами. Активная фигура: {_active.Config.Name}");
    }


    private void InvokeChannged(RuntimeStats active)
    {
        if (isPlayerTeam)
        {
            OnPlayerChanged?.Invoke(active);
        }
        else if (!isPlayerTeam)
        {
            OnEnemyChanged?.Invoke(active);
        }
    }

    public void OnFigurineDied(RuntimeStats dead)
    {
        var deadReserve = _active;
        if (dead == _active)
        {
            _active = _reserve;
            _reserve = null;

            frontIcon.image.sprite = _active.Config.Icon;
            
            backIcon.image.sprite = deadReserve.Config.Icon;
            backIcon.interactable = false;
            
            InvokeChannged(_active);
            Debug.Log($"IconsUIController: Фигура {dead.Config.Name} умерла. Новая активная фигура: {_active.Config.Name}");
        }

    }

    private void RestartIcons()
    {
        frontIcon.gameObject.SetActive(false);
        backIcon.gameObject.SetActive(false);
        backIcon.interactable = true;
        _active = null;
        _reserve = null;
    }

}
