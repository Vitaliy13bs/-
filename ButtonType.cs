using UnityEngine;

public class ButtonType : MonoBehaviour
{
    public UiListFigurine.ButtonType buttonType;

    [SerializeField] private UiListFigurine uiList;

    public void OnClick()
    {
        uiList.ClickedButton(buttonType);
    }

}
