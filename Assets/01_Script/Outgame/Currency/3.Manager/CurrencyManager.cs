using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 골드와 젬 같은 재화의 잔액을 들고 더하고 빼는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    private const string LoginSceneName = "LoginScene";

    private ICurrencyRepository _repository;

    // 재화가 바뀔 때마다 바뀐 뒤의 잔액을 담아 호출되는 이벤트.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인하지 않았으면 경고를 남기고 로그인 씬을 연다. 씬이 바뀌기 전까지는 0으로 채워 둔다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다. (CurrencyManager)");
            FillZero();
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 진행 데이터를 받아 둔 통합 저장소가 없으면 잔액을 읽을 수 없다. 경고를 남기고 로그인 씬을 연다.
        if (PlayerDataManager.Instance == null || !PlayerDataManager.Instance.IsLoaded)
        {
            Debug.LogWarning("진행 데이터를 받아 두지 않아 LoginScene을 엽니다. (CurrencyManager)");
            FillZero();
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 업그레이드와 함께 쓰는 통합 저장소에서 저장된 잔액을 불러온다.
        _repository = PlayerDataManager.Instance.CurrencyRepository;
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

    private void FillZero()
    {
        // 재화 종류마다 0을 넣는다.
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = new Currency((CurrencyType)i, 0);
        }
    }

    private void SaveAndNotify(Currency balance)
    {
        // 바뀐 종류의 잔액 하나만 저장하고 구독자에게 알린다. 저장소가 없으면(로그인 전) 저장하지 않는다.
        _repository?.Save(balance);
        OnCurrencyChanged?.Invoke(balance);
    }
}
