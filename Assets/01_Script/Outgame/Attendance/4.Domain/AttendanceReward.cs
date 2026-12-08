using System;
using UnityEngine;

// 출석 한 칸의 보상 기획 값. 칸 번호는 표에서의 자리로 정하므로 여기에는 없다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;
    public double Amount => _amount;

    // 이 칸에서 주는 보상. 종류와 금액을 Currency 한 값으로 묶는다.
    public Currency ToCurrency()
    {
        return new Currency(_type, _amount);
    }
}
