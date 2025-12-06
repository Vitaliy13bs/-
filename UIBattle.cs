using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class UIBattle : MonoBehaviour
{
    [Header("Character UI")]
    [SerializeField] private ChacterUI playerUI;
    [SerializeField] private ChacterUI enemyUI;
    
    [Header("Start Game UI")]
    [SerializeField] private TextMeshProUGUI[] startText;
    [SerializeField] private GameObject panelFigurine;
    [SerializeField] private Image[] playerIcon;
    [SerializeField] private Image[] enemyIcon;
    [SerializeField] private Image strip;

    [Header("Team figurine for ui")]
    private List<RuntimeStats> _teamPlayer;
    private List<RuntimeStats> _teamEnemy;

    public static event Action<int> OnAbilityUsed;
    [SerializeField] private IconsUIController[] icons; // 1 - игрок, 2 - враг

    private int selectPlayer = 0;
    private int selectEnemy = 0;



    public void Init(List<RuntimeStats> teamPlayer, List<RuntimeStats> teamEnemy)
    {
        playerUI.Bind(teamPlayer);
        enemyUI.Bind(teamEnemy);

        _teamPlayer = teamPlayer;
        _teamEnemy = teamEnemy;

        icons[0].Init(teamPlayer);
        icons[1].Init(teamEnemy);
    }



    private void OnEnable()
    {
        TargetController.OnTargetChanged += UpdateTargetUIPlayer;
        BattleManager.OnGameActive += ChangeActiveGame;
        BattleManager.OnGameStarted += StartGame;
        BattleManager.OnGameEndEvent += ResetIntroUI;
        BattleManager.OnActiveChanged += ChangeIconsEnemy;
        BattleManager.OnPlayerDead += ChangeIconsPlayer;
        IconsUIController.OnEnemyChanged += UpdateEnemyUI;
    }

    private void OnDisable()
    {
        TargetController.OnTargetChanged -= UpdateTargetUIPlayer;
        BattleManager.OnGameActive -= ChangeActiveGame;
        BattleManager.OnGameStarted -= StartGame;
        BattleManager.OnGameEndEvent -= ResetIntroUI;
        
        BattleManager.OnActiveChanged -= ChangeIconsEnemy;
        BattleManager.OnPlayerDead -= ChangeIconsPlayer;
        IconsUIController.OnEnemyChanged -= UpdateEnemyUI;
    }
   
    private void StartGame()
    {
        StartCoroutine(StartGameCoroutine());
    }

    private void UpdateTargetUIPlayer(RuntimeStats _targetPlayer)
    {
        playerUI.SetCurrent(_targetPlayer);
    }

    public void AbilityButtonClick(int index)
    {
        Debug.Log($"UIButton click, index = {index}");
        OnAbilityUsed.Invoke(index);
    }

    public void UpdateEnemyUI(RuntimeStats enemyStats)
    {
        enemyUI.SetCurrent(enemyStats);
    }

    private void ChangeActiveGame(bool isActive)
    {
        playerUI.ChangeActiveUI(isActive);
        enemyUI.ChangeActiveUI(isActive);
    }

    private IEnumerator StartGameCoroutine()
    {
        startText[0].gameObject.SetActive(true);
        startText[1].gameObject.SetActive(true);
        yield return new WaitForSeconds(1.0f);

        startText[0].gameObject.SetActive(false);
        startText[1].gameObject.SetActive(false);
        yield return new WaitForSeconds(1f);

        panelFigurine.SetActive(true);

        foreach (var figurine in _teamPlayer)
        {
            playerIcon[selectPlayer].sprite = figurine.Config.Icon;
            playerIcon[selectPlayer].gameObject.SetActive(true);
            selectPlayer++;
        }
    
        foreach (var figurine in _teamEnemy)
        {
            enemyIcon[selectEnemy].sprite = figurine.Config.Icon;
            enemyIcon[selectEnemy].gameObject.SetActive(true);
            selectEnemy++;
        }

        yield return new WaitForSeconds(4f);
        panelFigurine.SetActive(false);

        strip.gameObject.SetActive(true);

    }

    private void ResetIntroUI()
    {
        strip.gameObject.SetActive(false);
        
        selectEnemy = 0;
        selectPlayer = 0;
        
        foreach (var icon in playerIcon)
        {
            icon.gameObject.SetActive(false);
        }
        foreach (var icon in enemyIcon)
        {
            icon.gameObject.SetActive(false);
        }
    }

    private void ChangeIconsPlayer(RuntimeStats _player)
    {
        icons[0].OnFigurineDied(_player);
    }

    private void ChangeIconsEnemy(RuntimeStats _enemy)
    {
        icons[1].OnFigurineDied(_enemy);
    }

}




