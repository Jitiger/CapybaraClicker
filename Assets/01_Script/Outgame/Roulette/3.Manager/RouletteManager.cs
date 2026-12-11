using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 룰렛 상태를 들고 저장하며, 오늘 날짜로 계산한 값을 화면에 내어 주는 싱글톤 클래스.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteRewardTableSO _rewardTable;

    private const string LoginSceneName = "LoginScene";

    private IRouletteRepository _repository;
    private IDateProvider _dateProvider;
    private Roulette _roulette;

    // 당첨 칸을 뽑을 때 쓰는 난수. 엔티티와 표는 난수를 모르고 값만 받는다(ADR-6).
    private System.Random _random;

    // 앱 복귀 때 달라졌는지 견주려고 들고 있는 직전의 "오늘 남은 횟수".
    private int _lastRemainingCount;

    // 룰렛 상태가 바뀔 때마다 바뀐 상태와 함께 호출되는 이벤트. RedDot과 룰렛 창이 함께 갱신된다.
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    protected override void OnAwake()
    {
        // 보상 표가 규칙을 어겼으면 시작할 수 없다(ADR-2). 틀린 점은 모아 한 번에 알린다.
        IReadOnlyList<string> problems = RouletteRewardTableSO.Validate(_rewardTable);
        if (problems.Count > 0)
        {
            throw new InvalidOperationException("RouletteRewardTable이 규칙을 어겼습니다. " + string.Join(" ", problems));
        }

        // 오늘 날짜는 기기 시계에서 읽는다(ADR-1). 난수는 매니저가 하나만 들고 쓴다(ADR-6).
        _dateProvider = new DeviceDateProvider();
        _random = new System.Random();

        // 로그인하지 않았으면 경고를 남기고 로그인 씬을 연다. 씬이 바뀌기 전까지는 처음 상태로 들고 있는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다. (RouletteManager)");
            _roulette = new Roulette();
            _lastRemainingCount = RemainingCount;
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 계정의 저장소를 만들어 저장된 룰렛을 불러온다.
        _repository = new PlayerPrefsRouletteRepository(AccountManager.Instance.Email);
        _roulette = _repository.Load();
        _lastRemainingCount = RemainingCount;
    }

    // 지금 들고 있는 룰렛 상태. 읽기만 할 수 있다.
    public IReadOnlyRoulette Current => _roulette;

    // 하루에 공짜로 돌릴 수 있는 횟수.
    public int DailySpinCount => _rewardTable != null ? _rewardTable.DailySpinCount : 0;

    // 오늘 남은 횟수. 화면은 날짜를 모르고 이 값만 읽는다(ADR-3).
    public int RemainingCount => _roulette != null ? _roulette.GetRemainingCount(_dateProvider.Today, DailySpinCount) : 0;

    // 오늘 돌릴 수 있는가.
    public bool CanSpin => _roulette != null && _roulette.CanSpin(_dateProvider.Today, DailySpinCount);

    public RouletteSlot GetSlot(int index)
    {
        // 이 칸의 기획 값을 표에서 읽어 준다.
        return _rewardTable.GetSlot(index);
    }

    public int PickSlotIndex()
    {
        // 0 이상 가중치 합 미만의 값을 만들어 넘긴다. 뽑는 규칙은 Roulette이 가진다(ADR-6).
        int totalWeight = Roulette.GetTotalWeight(_rewardTable.Slots);
        return Roulette.PickSlotIndex(_rewardTable.Slots, _random.NextDouble() * totalWeight);
    }

    public bool TrySpin()
    {
        // 한 번의 돌리기에서 날짜는 한 번만 읽는다(ADR-4).
        DateTime today = _dateProvider.Today;
        if (_roulette == null || !_roulette.TrySpin(today, DailySpinCount))
        {
            return false;
        }

        // 돌린 것으로 적고 저장한 뒤 한 번만 알린다. 저장소가 없으면(로그인 전) 저장하지 않는다.
        _repository?.Save(_roulette);
        _lastRemainingCount = _roulette.GetRemainingCount(today, DailySpinCount);
        OnRouletteChanged?.Invoke(_roulette);
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아왔을 때만 다시 판정한다(ADR-5).
        if (!hasFocus || _roulette == null)
        {
            return;
        }

        // 남은 횟수가 달라졌을 때만 한 번 알린다. 같은 날이면 아무것도 하지 않는다.
        int remainingCount = RemainingCount;
        if (remainingCount == _lastRemainingCount)
        {
            return;
        }

        _lastRemainingCount = remainingCount;
        OnRouletteChanged?.Invoke(_roulette);
    }
}
