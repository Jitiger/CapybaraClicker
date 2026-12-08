using System;
using UnityEngine;

// 출석 한 칸의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private int _day;
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public int Day => _day;
    public CurrencyType CurrencyType => _currencyType;
    public double Amount => _amount;

    // 이 칸에서 주는 보상. 종류와 금액을 Currency 한 값으로 묶는다.
    public Currency Reward => new Currency(_currencyType, _amount);
}
