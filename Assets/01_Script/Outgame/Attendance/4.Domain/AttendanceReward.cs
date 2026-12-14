// 출석 한 칸의 보상 기획 값. 칸 번호는 표에서의 자리로 정하므로 여기에는 없다.
public class AttendanceReward
{
    private readonly CurrencyType _type;
    private readonly double _amount;

    public AttendanceReward(CurrencyType type, double amount)
    {
        // 한 번 정해지면 바뀌지 않는다. 규칙 검사는 표가 맡는다.
        _type = type;
        _amount = amount;
    }

    public CurrencyType Type => _type;
    public double Amount => _amount;

    // 이 칸에서 주는 보상. 종류와 금액을 Currency 한 값으로 묶는다.
    public Currency ToCurrency()
    {
        return new Currency(_type, _amount);
    }
}
