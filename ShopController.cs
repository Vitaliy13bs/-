using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class ShopController : MonoBehaviour
{

    [SerializeField] private MoneyManager moneyManager;
    [SerializeField] private SelectionController selectionController;

    private void OnEnable()
    {
        UIShop.OnFigurineClicked += BuyFigurine;
    }

    private void OnDisable()
    {
        UIShop.OnFigurineClicked -= BuyFigurine;
    }

    private void BuyFigurine(FigurineConfig config)
    {
        var stats = new RuntimeStats(config);
        AttemptPurchase(config.Cost, stats);
    }

    private void AttemptPurchase(int cost, RuntimeStats figurine)
    {
        if (moneyManager != null)
        {
            if (moneyManager.SpendMoney(cost))
            {
                selectionController.AddFigurineToList(figurine);
            }
            else
            {
                Debug.Log("Not enough money to purchase ");
            }
        }
    }

}
