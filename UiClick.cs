using UnityEngine;
using UnityEngine.EventSystems;

public class UiClick : MonoBehaviour , IPointerDownHandler, IPointerUpHandler
{
    private float pressScale = 0.93f;

    private Vector3 _originalScale;

    private void Start()
    {
        _originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = _originalScale * pressScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = _originalScale;
    }

    private void OnDisable()
    {
        transform.localScale = _originalScale;
    }
}
