using DG.Tweening;
using UnityEngine;

// 맞으면 그림을 잠깐 빨갛게 번쩍이게 하는 피드백.
[RequireComponent(typeof(SpriteRenderer))]
public class FlashFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    private void Awake()
    {
        // SpriteRenderer와 원래 색을 기억해 둔다.
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    private void OnDestroy()
    {
        // 남은 Tween을 끊는다.
        _spriteRenderer.DOKill();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 이전 Tween을 끊고 번쩍임 색으로 바꾼 뒤 원래 색으로 되돌린다.
        _spriteRenderer.DOKill();
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}
