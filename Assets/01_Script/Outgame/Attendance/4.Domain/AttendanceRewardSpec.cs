using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값. 서버가 보상표를 주지 못할 때 대신 쓰려고 에셋에 적어 둔다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;
    public double Amount => _amount;

    // 표에 담을 보상 값으로 바꾼다. 규칙 검사는 표가 맡는다.
    public AttendanceReward ToReward()
    {
        return new AttendanceReward(_type, _amount);
    }
}
