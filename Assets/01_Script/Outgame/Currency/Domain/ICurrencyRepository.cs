// 재화 잔액을 읽고 적는 저장 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface ICurrencyRepository
{
    // 이 종류의 잔액을 읽는다. 저장된 값이 없으면 0을 돌려준다.
    double Load(CurrencyType type);

    // 이 종류의 잔액을 적는다.
    void Save(CurrencyType type, double balance);
}
