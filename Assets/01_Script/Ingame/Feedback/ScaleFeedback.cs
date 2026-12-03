using DG.Tweening;
using UnityEngine;

// 맞으면 그림을 DOPunchScale로 움찔하게 하는 피드백.
public class ScaleFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    private Vector3 _originalScale;

    private void Awake()
    {
        // 원래 크기를 기억해 둔다.
        _originalScale = transform.localScale;
    }

    private void OnDestroy()
    {
        // 남은 Tween을 끊는다.
        transform.DOKill();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 이전 Tween을 끊고 원래 크기에서 다시 튕긴다.
        transform.DOKill();
        transform.localScale = _originalScale;
        transform.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}
