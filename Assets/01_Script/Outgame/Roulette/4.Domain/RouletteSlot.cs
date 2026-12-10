using System;
using UnityEngine;

// 룰렛 한 칸의 기획 값. 칸 번호는 표에서의 자리로 정하므로 여기에는 없다.
[Serializable]
public class RouletteSlot
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;
    [SerializeField] private int _weight;

    public CurrencyType Type => _type;
    public double Amount => _amount;

    // 이 칸이 뽑힐 몫. 클수록 자주 뽑힌다. 확률은 가중치 ÷ 가중치 합이다.
    public int Weight => _weight;

    // 이 칸에서 주는 보상. 종류와 개수를 Currency 한 값으로 묶는다.
    public Currency ToCurrency()
    {
        return new Currency(_type, _amount);
    }
}
