using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject figurenesCatalogPanel;
    [SerializeField] private GameObject figurineShopPanel;
    [SerializeField] private GameObject background;
    
    public static event Action OnStartGame;
    public static event Action OnFigurineCollectionOpen;


    private void OnEnable()
    {
        GameManager.OnGameStart += CanOpen;
        GameManager.OnDisablePanel += OpenDoor;
        XpRewards.OnRewardEnd += CloseDoor;
    }

    private void OnDisable()
    {
        GameManager.OnGameStart -= CanOpen;
        GameManager.OnDisablePanel -= OpenDoor;
        XpRewards.OnRewardEnd -= CloseDoor;
    }

    public void CanOpen()
    {
        OnStartGame?.Invoke();
    }

    public void OpenDoor()
    {
        background.SetActive(false);
    }

    public void CloseDoor()
    {
        background.SetActive(true);
    }

    public void OpenCatalogFigurenes(int index)
    {
        if (index == 1)
        {
            figurenesCatalogPanel.SetActive(true);
            OnFigurineCollectionOpen?.Invoke();

        }
        else if (index == 2) 
        {
            figurenesCatalogPanel.SetActive(false);
        }
    }

    public void OpenAndCloseShop(int index)
    {
        if (index == 1)
        {
            figurineShopPanel.SetActive(true);
        }
        else if (index == 2)
        {
            figurineShopPanel.SetActive(false);
        }
    
    
    }

}
