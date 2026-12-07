using System;

// 골드와 젬 같은 재화의 잔액을 들고 더하고 빼는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    private ICurrencyRepository _repository;

    // 재화가 바뀔 때마다 바뀐 뒤의 잔액을 담아 호출되는 이벤트.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 저장소를 만들고 저장된 잔액을 불러온다.
        _repository = new PlayerPrefsCurrencyRepository();
        LoadBalances();
    }

    public Currency Get(CurrencyType type)
    {
        // 이 종류의 잔액을 돌려준다.
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 아무것도 하지 않는다.
        if (amount.IsZero)
        {
            return;
        }

        // 같은 종류의 잔액에 더하고 저장한 뒤 알린다.
        int index = (int)amount.Type;
        _balances[index] += amount;
        SaveAndNotify(_balances[index]);
    }

    public bool TrySpend(Currency amount)
    {
        // 0이거나 잔액이 모자라면 빼지 않는다.
        int index = (int)amount.Type;
        if (amount.IsZero || _balances[index] < amount)
        {
            return false;
        }

        // 잔액에서 빼고 저장한 뒤 알린다.
        _balances[index] -= amount;
        SaveAndNotify(_balances[index]);
        return true;
    }

    private void LoadBalances()
    {
        // 재화 종류마다 저장소에서 자기 종류의 잔액을 불러온다.
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    private void SaveAndNotify(Currency balance)
    {
        // 바뀐 종류의 잔액 하나만 저장하고 구독자에게 알린다.
        _repository.Save(balance);
        OnCurrencyChanged?.Invoke(balance);
    }
}
