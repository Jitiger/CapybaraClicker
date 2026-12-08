using System;
using UnityEngine;

// 피버 한 벌의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks = 30;
    [SerializeField] private float _durationSeconds = 10f;
    [SerializeField] private float _damageMultiplier = 2f;

    // 피버를 켜는 데 필요한 손 클릭 수.
    public int RequiredClicks => _requiredClicks;

    // 피버가 이어지는 초.
    public float DurationSeconds => _durationSeconds;

    // 피버 중 대미지에 곱하는 배수.
    public float DamageMultiplier => _damageMultiplier;
}
