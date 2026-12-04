using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// 때린 자리에서 대미지 숫자를 띄웠다가 사라지게 하는 클래스. 끝나면 풀로 돌아간다.
public class DamageFloater : MonoBehaviour
{
    private static readonly Color AutoColor = new Color(0.53f, 0.81f, 0.98f);

    [SerializeField] private TextMeshPro _damageText;

    [Header("연출")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _fadeDelay = 0.4f;
    [SerializeField] private float _autoScale = 0.85f;

    private Sequence _sequence;
    private Action<DamageFloater> _onFinished;

    private void OnDisable()
    {
        // 풀로 돌아가거나 꺼질 때 남은 연출을 끊는다.
        _sequence?.Kill();
        _sequence = null;
    }

    public void Show(ClickInfo clickInfo, Action<DamageFloater> onFinished)
    {
        // 끝났을 때 부를 콜백을 기억한다.
        _onFinished = onFinished;

        // 이전 연출이 남아 있으면 끊는다.
        _sequence?.Kill();

        // 누가 때렸는지에 따라 색과 크기를 정한다.
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? Color.white : AutoColor;
        float targetScale = isManual ? 1f : _autoScale;

        // 위치, 글자, 색, 크기를 처음 상태로 맞춘다.
        transform.position = clickInfo.HitPosition;
        transform.localScale = Vector3.one * (targetScale * 0.3f);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;

        // 튀어나오고, 올라가고, 흐려지는 연출을 한 Sequence로 묶는다.
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(clickInfo.HitPosition.y + _riseDistance, _riseDuration).SetEase(Ease.OutCubic));
        _sequence.Insert(_fadeDelay, DOTween.ToAlpha(() => _damageText.color, c => _damageText.color = c, 0f, _riseDuration - _fadeDelay));
        _sequence.OnComplete(Finish);
    }

    private void Finish()
    {
        // 연출이 끝났음을 알리고, 콜백이 없으면 스스로 끈다.
        _sequence = null;
        if (_onFinished != null)
        {
            _onFinished(this);
            return;
        }

        gameObject.SetActive(false);
    }
}
