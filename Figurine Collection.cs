using UnityEngine;

public class FigurineCollection : MonoBehaviour
{
    public RuntimeStats _stats;
    private SelectionController select;

    public void OnClick()
    {
        select.ClickedFigurine(_stats);
    }

    public void Setup(RuntimeStats stats, SelectionController selectionController)
    {
        _stats = stats;
        select = selectionController;
        Debug.Log($"Фигурка {_stats.Config.Name} настроена в коллекции.");
    }

}
