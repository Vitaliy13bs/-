using UnityEngine;
using DG.Tweening;

public class JellyIdle : MonoBehaviour
{
    [SerializeField] private float scaleUp = 1.08f;
    [SerializeField] private float duration = 0.6f;

    private void Start()
    {
        Vector3 _baseScale = transform.localScale;

        transform.DOScale(_baseScale * 1.05f, 0.25f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}
