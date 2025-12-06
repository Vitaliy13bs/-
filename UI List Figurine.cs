using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiListFigurine : MonoBehaviour
{
    [SerializeField] private SelectionController _select;
    [SerializeField] private Button[] prefabsButton;
    [SerializeField] private Button[] btnSelectedIcons;
    private RuntimeStats current;
    public enum ButtonType
    {
        Add,
        Delete,
        Sell,
        OpenGadgets,
        OpenPassives
    }
    public ButtonType buttonType;

    [Header("Figurine Icon Controller")]
    [SerializeField] private TextMeshProUGUI figurineNameText;
    [SerializeField] private TextMeshProUGUI figurineHpText;
    [SerializeField] private TextMeshProUGUI figurineDamageText;
    [SerializeField] private TextMeshProUGUI figurineLevelText;

    [SerializeField] private GameObject panelFigurineDescription;

    private void OnEnable()
    {
        _select.OnFigurineSelected += UpdateUiIcon;
        UIManager.OnFigurineCollectionOpen += OnPanelOpen;
    }
    
    private void OnDisable()
    {
        _select.OnFigurineSelected -= UpdateUiIcon;
        UIManager.OnFigurineCollectionOpen -= OnPanelOpen;
    }

    private void OnPanelOpen()
    {
        var stats = _select.GetOwned();
        CloseButtons(prefabsButton);
        UpdateList(stats);
    }
   

    private void UpdateList(List<RuntimeStats> stats)
    {
        CloseButtons(prefabsButton);
        for (int i = 0; i < stats.Count; i++)
        {
            prefabsButton[i].gameObject.SetActive(true);
            prefabsButton[i].image.sprite = stats[i].Config.Icon;
            prefabsButton[i].GetComponent<FigurineCollection>().Setup(stats[i], _select);
            Debug.Log($" нопка дл€ фигурки {stats[i]} обновлена, данные которые были установлены: {stats[i].Config}");

        }
    }

    private void CloseButtons(Button[] buttons)
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].gameObject.SetActive(false);
        }
    }


    private void UpdateUiIcon(RuntimeStats figurine)
    {
        current = figurine;
        OpenAndClosePanelFigurine(0);
        figurineNameText.text = figurine.Config.Name;
        figurineHpText.text = $"{figurine.MaxHp}";
        figurineDamageText.text = $"{figurine.MaxAttack}";
        figurineLevelText.text = $"{figurine.currentLv}";
        Debug.Log("Subscribed to OnFigurineSelected event in UISelect.");

    }

    public void OpenAndClosePanelFigurine(int index)
    {
        if (index == 0)
        {
            panelFigurineDescription.SetActive(true);
        }
        else if (index == 1)
        {
            panelFigurineDescription.SetActive(false);
        }
    }

    public void ClickedButton(ButtonType type)
    {
        switch(type)
        {
            case ButtonType.Add:
                if (_select.AddListFigurine())
                {
                    btnSelectedIcons[_select.TeamCount].gameObject.SetActive(true);
                    btnSelectedIcons[_select.TeamCount].image.sprite = current.Config.Icon;                }               

                break;
            case ButtonType.Delete:
                _select.RemoveListFigurine();
                btnSelectedIcons[_select.TeamCount].gameObject.SetActive(false);
                break;
            case ButtonType.Sell:
                _select.SellFigurine(current);
                OpenAndClosePanelFigurine(1);
                UpdateList(_select.GetOwned());
                break;
            case ButtonType.OpenGadgets:
                Debug.Log("Open Gadgets button clicked");
                break;
            case ButtonType.OpenPassives:
                Debug.Log("Open Passives button clicked");
                break;
        }
    }


}