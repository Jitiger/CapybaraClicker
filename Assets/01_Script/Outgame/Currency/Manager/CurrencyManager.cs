using System;

// 골드와 젬 같은 재화의 잔액을 들고 더하고 빼는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    private ICurrencyRepository _repository;

    // 재화가 바뀔 때마다 바뀐 종류를 담아 호출되는 이벤트.
    public event Action<CurrencyType> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 저장소를 만들고 저장된 잔액을 불러온다.
        _repository = new PlayerPrefsCurrencyRepository();
        LoadBalances();
    }

    public double Get(CurrencyType type)
    {
        // 이 종류의 잔액을 돌려준다.
        return _balances[(int)type];
    }

    public void Add(CurrencyType type, double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 잔액을 더하고 저장한 뒤 알린다.
        _balances[(int)type] += amount;
        SaveAndNotify(type);
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 0 이하이거나 잔액이 모자라면 빼지 않는다.
        if (amount <= 0 || _balances[(int)type] < amount)
        {
            return false;
        }

        // 잔액을 빼고 저장한 뒤 알린다.
        _balances[(int)type] -= amount;
        SaveAndNotify(type);
        return true;
    }

    private void LoadBalances()
    {
        // 재화 종류마다 저장소에서 잔액을 불러온다.
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    private void SaveAndNotify(CurrencyType type)
    {
        // 바뀐 종류의 잔액 하나만 저장하고 구독자에게 알린다.
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke(type);
    }
}
