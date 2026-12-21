using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 상태를 들고 저장하며, 오늘 날짜로 계산한 값을 화면에 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 보상 표를 받아 올 게임 서버의 주소. 기획 에셋이 아니라 여기서 받는다.
    [SerializeField] private string _rewardTableUrl = "https://capybara-server-ttzs.onrender.com/tables/attendance";

    // 서버가 보상 표를 주지 못할 때만 대신 쓰는 기획 값. 서버가 살아 있으면 쓰지 않는다.
    [SerializeField] private AttendanceRewardTableSO _fallbackRewardTable;

    private const string LoginSceneName = "LoginScene";

    private IAttendanceRepository _repository;
    private IAttendanceRewardSource _rewardSource;
    private IDateProvider _dateProvider;
    private Attendance _attendance;

    // 서버에서 받아 둔 보상 표. 다 받기 전에는 없다.
    private AttendanceRewardTable _rewardTable;

    // 서버 시각을 받는 중이면 true다. 그동안 또 받지 않는다.
    private bool _isSyncing;

    // 서버 시각을 받으려다 실패했으면 true다. 출석 창이 이유를 보여 준다.
    private bool _hasClockSyncFailed;

    // 출석 상태가 바뀔 때마다 바뀐 상태와 함께 호출되는 이벤트. RedDot과 출석 창이 함께 갱신된다.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 서버에서 보상 표를 다 받았을 때 한 번 호출되는 이벤트. 출석 창이 이때 보상 글을 채운다.
    public event Action OnRewardTableLoaded;

    protected override void OnAwake()
    {
        // 오늘 날짜는 기기가 아니라 게임 서버의 시계에서 읽는다. 기기 날짜는 플레이어가 바꿀 수 있다.
        _dateProvider = new ServerDateProvider();

        // 로그인하지 않았으면 경고를 남기고 로그인 씬을 연다. 씬이 바뀌기 전까지는 처음 출석으로 들고 있는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다. (AttendanceManager)");
            _attendance = new Attendance();
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 계정의 저장소를 만들어 저장된 출석을 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);
        _attendance = _repository.Load();

        // 보상 표는 기획 에셋이 아니라 게임 서버의 CSV에서 받아 온다.
        _rewardSource = new ServerAttendanceRewardSource(_rewardTableUrl);
        LoadRewardTable();

        // 게임이 시작될 때 서버 시각을 한 번 받는다.
        SyncClockAsync().Forget();
    }

    // 서버 시각을 받아 두고, 받을 수 있는 상태가 바뀌었으면 알린다.
    private async UniTaskVoid SyncClockAsync()
    {
        // 1. 이미 받는 중이면 또 받지 않는다. 시작과 앱 복귀가 겹칠 수 있다.
        if (_isSyncing)
        {
            return;
        }

        // 2. 서버에 지금 시각을 묻는다.
        _isSyncing = true;
        bool isSynced = await ServerClock.SyncAsync();
        _isSyncing = false;

        // 3. 기다리는 사이에 매니저가 사라졌으면 더 할 일이 없다.
        if (this == null)
        {
            return;
        }

        // 4. 받지 못했는지 적어 둔다. 전에 받아 둔 시각이 있으면 그 시각으로 계속 판정한다.
        _hasClockSyncFailed = !isSynced;

        // 5. 받을 수 있는 상태가 바뀌었으니 알린다. 실패해도 출석 창이 이유를 보이도록 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
    }

    // 서버에서 보상 표를 받아 둔다. 부른 쪽이 기다리지 않으므로 async void로 둔다.
    private async void LoadRewardTable()
    {
        // 1. 서버에서 받아 본다. 받지 못했거나 내용이 규칙을 어겼으면 null이 온다.
        AttendanceRewardTable table = await LoadFromServerAsync();

        // 2. 기다리는 사이에 매니저가 사라졌으면 더 할 일이 없다.
        if (this == null)
        {
            return;
        }

        // 3. 서버를 쓸 수 없으면 적어 둔 기획 값으로 간다.
        if (table == null)
        {
            table = _fallbackRewardTable == null ? null : _fallbackRewardTable.ToTable();
        }

        // 4. 기획 값마저 규칙을 어겼으면 보상을 줄 수 없다(ADR-2). 틀린 점은 모아 한 번에 알린다.
        IReadOnlyList<string> problems = AttendanceRewardTable.Validate(table);
        if (problems.Count > 0)
        {
            Debug.LogError("출석 보상표를 쓸 수 없어 출석 보상을 줄 수 없습니다. " + string.Join(" ", problems));
            return;
        }

        // 5. 다 받은 뒤에 한 번만 알린다. 출석 창은 이때 보상 글을 채운다.
        _rewardTable = table;
        OnRewardTableLoaded?.Invoke();
    }

    // 서버에서 보상 표를 받아 검사까지 마치고 돌려준다. 쓸 수 없으면 까닭을 남기고 null을 준다.
    private async Task<AttendanceRewardTable> LoadFromServerAsync()
    {
        AttendanceRewardTable table;

        try
        {
            // 서버가 살아 있으면 서버의 CSV가 유일한 기준이다.
            table = await _rewardSource.LoadAsync();
        }
        catch (Exception exception)
        {
            // 서버가 꺼졌거나 CSV가 깨졌다. 게임을 멈추지 않고 기획 값으로 간다.
            Debug.LogWarning($"출석 보상표를 서버에서 받지 못해 기획 값을 씁니다: {exception.Message}");
            return null;
        }

        // 서버가 답은 했어도 내용이 규칙을 어길 수 있다. 이때도 기획 값으로 간다.
        IReadOnlyList<string> problems = AttendanceRewardTable.Validate(table);
        if (problems.Count > 0)
        {
            Debug.LogWarning("서버가 보낸 출석 보상표가 규칙을 어겨 기획 값을 씁니다. " + string.Join(" ", problems));
            return null;
        }

        return table;
    }

    // 지금 들고 있는 출석 상태. 읽기만 할 수 있다.
    public IReadOnlyAttendance Current => _attendance;

    // 서버 시각을 받아 오늘 날짜를 알 수 있는가. 받기 전에는 보상을 줄 수 없다.
    public bool IsClockSynced => ServerClock.IsSynced;

    // 서버 시각을 받으려다 실패했고, 그 전에 받아 둔 시각도 없는가. 출석 창이 이유를 보여 준다.
    public bool HasClockSyncFailed => _hasClockSyncFailed && !ServerClock.IsSynced;

    // 오늘 보상을 받을 수 있는가. 서버 시각을 받기 전에는 받을 수 없다.
    public bool CanClaim => IsClockSynced && _attendance != null && _attendance.CanClaim(_dateProvider.Today);

    // 오늘 받을 칸(1~7). 이미 받았거나 서버 시각을 받기 전이면 없다.
    public int? ClaimableDay => IsClockSynced ? _attendance?.GetClaimableDay(_dateProvider.Today) : null;

    // 체크로 보일 칸 수(0~7). 서버 시각을 받기 전에는 저장된 받은 칸 수를 그대로 보인다.
    public int CheckedCount
    {
        get
        {
            if (_attendance == null)
            {
                return 0;
            }

            return IsClockSynced ? _attendance.GetCheckedCount(_dateProvider.Today) : _attendance.ClaimedCount;
        }
    }

    // 서버에서 보상 표를 받아 쓸 수 있는 상태인가.
    public bool IsRewardTableReady => _rewardTable != null;

    public Currency GetReward(int day)
    {
        // 아직 표를 받지 못했으면 줄 보상을 알 수 없다. 물어보기 전에 IsRewardTableReady로 확인한다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("출석 보상표를 아직 받지 못했습니다.");
        }

        // 이 일차의 보상을 표에서 읽어 준다.
        return _rewardTable.GetReward(day);
    }

    public bool TryClaim()
    {
        // 서버 시각을 받기 전에는 오늘이 며칠인지 모르므로 받지 못하게 막는다.
        if (!IsClockSynced)
        {
            return false;
        }

        // 한 번의 수령에서 날짜는 한 번만 읽는다(ADR-4).
        DateTime today = _dateProvider.Today;
        if (_attendance == null || !_attendance.TryClaim(today))
        {
            return false;
        }

        // 받은 것으로 적고 저장한 뒤 한 번만 알린다. 저장소가 없으면(로그인 전) 저장하지 않는다.
        _repository?.Save(_attendance);
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아왔을 때만 다시 판정한다(ADR-5). 로그인 전이면 저장소가 없으므로 하지 않는다.
        if (!hasFocus || _repository == null)
        {
            return;
        }

        // 백그라운드에 있는 동안 시간이 흘렀으므로 서버 시각을 다시 받는다. 다 받으면 SyncClockAsync가 알린다.
        SyncClockAsync().Forget();
    }
}
