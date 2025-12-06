using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SelectionController selectController;
    [SerializeField] private BattleManager battle;
    public static event Action OnGameStart;  
    public static event Action OnDisablePanel;
    private List<RuntimeStats> currentTeamFigurines = new List<RuntimeStats>();

    private void OnEnable()
    {
        SelectionController.OnTeamUpdated += AddFigurineToTeam;
        UIManager.OnStartGame += TryStartGame;
        SelectionController.onTeamCleared += RemoveFigurineToTeam;
    }

    private void OnDisable()
    {
        SelectionController.OnTeamUpdated -= AddFigurineToTeam;
        UIManager.OnStartGame -= TryStartGame;
        SelectionController.onTeamCleared -= RemoveFigurineToTeam;
    }
    private void Update()
    {
        Debug.Log($"Текущая тима содержит {currentTeamFigurines.Count} фигурин");
    }


    private void TryStartGame()
    {
        if (selectController.CanPlay)
        {
            battle.Init(currentTeamFigurines);
            OnDisablePanel?.Invoke();
            Debug.Log($"Гейм менеджер передал тиму в батл менеджер а именно {currentTeamFigurines}");
        }
        else
        {
            Debug.Log("Нужна хотя бы 1 фигурка!");
        }
    }


    private void AddFigurineToTeam(RuntimeStats figurine)
    {
        currentTeamFigurines.Add(figurine);
    }

    private void RemoveFigurineToTeam(RuntimeStats figurine)
    {
        currentTeamFigurines.Remove(figurine);
    }


}

