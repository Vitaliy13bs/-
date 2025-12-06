using System;
using TMPro;
using UnityEngine;

public class UIShop : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    public static event Action<FigurineConfig> OnFigurineClicked;

    public void OnClickFigurine(FigurineConfig config)
    {
        OnFigurineClicked?.Invoke(config);
    }
}
