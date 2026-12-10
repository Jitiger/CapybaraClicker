using System;
using UnityEngine;

// 피버 기획 값 한 벌. 몇 번 눌러야 차는지, 몇 초 가는지, 대미지를 몇 배로 하는지를 담는다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks = 30;
    [SerializeField] private float _durationSeconds = 10f;
    [SerializeField] private double _damageMultiplier = 2d;

    // 게이지를 가득 채우는 데 드는 손 클릭 수.
    public int RequiredClicks => _requiredClicks;

    // 피버가 이어지는 시간(초).
    public float DurationSeconds => _durationSeconds;

    // 피버 중 대미지와 골드에 곱하는 배수.
    public double DamageMultiplier => _damageMultiplier;
}
