using DG.Tweening;
using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고, 움찔하며 빨갛게 번쩍인다.
public class Capybara : MonoBehaviour
{
    [Header("그림")]
    [SerializeField] private Transform _visual;

    [Header("움찔 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    [Header("번쩍임 (DOColor)")]
    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private Vector3 _originalScale;
    private Color _originalColor;

    private void Awake()
    {
        // Visual의 SpriteRenderer와 원래 크기·색을 기억해 둔다.
        _spriteRenderer = _visual.GetComponent<SpriteRenderer>();
        _originalScale = _visual.localScale;
        _originalColor = _spriteRenderer.color;
    }

    public void Hit(double damage)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (damage <= 0)
        {
            return;
        }

        // 대미지만큼 골드를 올린다.
        GameManager.Instance.AddGold(damage);

        // 이전 크기 Tween을 끊고 원래 크기에서 다시 튕긴다.
        _visual.DOKill();
        _visual.localScale = _originalScale;
        _visual.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);

        // 이전 색 Tween을 끊고 빨간색으로 바꾼 뒤 원래 색으로 되돌린다.
        _spriteRenderer.DOKill();
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}
