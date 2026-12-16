using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 다섯 개를 만들고 레벨을 올리며, 산 업그레이드로 파워를 계산하는 싱글톤 클래스.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Upgrade[] _upgrades = new Upgrade[Enum.GetValues(typeof(UpgradeType)).Length];

    private const string LoginSceneName = "LoginScene";

    private IUpgradeRepository _repository;

    // 레벨이 오를 때마다 오른 업그레이드를 담아 호출되는 이벤트.
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    protected override void OnAwake()
    {
        // 로그인하지 않았으면 경고를 남기고 로그인 씬을 연다. 씬이 바뀌기 전까지는 레벨 0으로 만들어 둔다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다. (UpgradeManager)");
            CreateUpgrades();
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 진행 데이터를 받아 둔 통합 저장소가 없으면 레벨을 읽을 수 없다. 경고를 남기고 로그인 씬을 연다.
        if (PlayerDataManager.Instance == null || !PlayerDataManager.Instance.IsLoaded)
        {
            Debug.LogWarning("진행 데이터를 받아 두지 않아 LoginScene을 엽니다. (UpgradeManager)");
            CreateUpgrades();
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 재화와 함께 쓰는 통합 저장소에서 저장된 레벨을 읽어 테이블의 줄마다 업그레이드를 만든다.
        _repository = PlayerDataManager.Instance.UpgradeRepository;
        CreateUpgrades();
    }

    // 클릭 파워. 더하는 업그레이드를 먼저 더하고 퍼센트 업그레이드를 곱한다.
    public double ClickPower =>
        (1 + Get(UpgradeType.ClickFlat).Effect)
        * (1 + Get(UpgradeType.ClickPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    // 오리의 자동 파워. 계산 순서는 클릭 파워와 같다.
    public double AutoPower =>
        (1 + Get(UpgradeType.AutoFlat).Effect)
        * (1 + Get(UpgradeType.AutoPercent).Effect / 100)
        * (1 + Get(UpgradeType.AllPercent).Effect / 100);

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 이 종류의 업그레이드를 읽기 전용으로 돌려준다.
        return _upgrades[(int)type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않는다.
        Upgrade upgrade = _upgrades[(int)type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 종류 하나만 저장하고 구독자에게 알린다. 저장소가 없으면(로그인 전) 저장하지 않는다.
        _repository?.SaveLevel(type, upgrade.Level);
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    private void CreateUpgrades()
    {
        // 테이블이 연결되지 않았으면 시작할 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 줄마다 저장된 레벨을 0~최대 레벨로 잘라 업그레이드를 만든다. 겹친 종류는 모아 둔다.
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int index = (int)spec.Type;
            if (_upgrades[index] != null)
            {
                duplicated.Add(spec.Type);
                continue;
            }

            int savedLevel = _repository != null ? _repository.LoadLevel(spec.Type) : 0;
            int level = Mathf.Clamp(savedLevel, 0, Mathf.Max(spec.MaxLevel, 0));
            _upgrades[index] = new Upgrade(spec, level);
        }

        // 빠진 종류를 모은다.
        List<UpgradeType> missing = new List<UpgradeType>();
        for (int i = 0; i < _upgrades.Length; i++)
        {
            if (_upgrades[i] == null)
            {
                missing.Add((UpgradeType)i);
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 문제인지 알린다.
        if (duplicated.Count > 0 || missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"UpgradeSpecTable에는 업그레이드 종류가 한 번씩 있어야 합니다. 빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }
    }
}
