using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 상태를 들고 저장하며, 오늘 날짜로 계산한 값을 화면에 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 보상 표를 받아 올 게임 서버의 주소. 기획 에셋이 아니라 여기서 받는다.
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance";

    // 서버가 보상 표를 주지 못할 때만 대신 쓰는 기획 값. 서버가 살아 있으면 쓰지 않는다.
    [SerializeField] private AttendanceRewardTableSO _fallbackRewardTable;

    private const string LoginSceneName = "LoginScene";

    private IAttendanceRepository _repository;
    private IAttendanceRewardSource _rewardSource;
    private IDateProvider _dateProvider;
    private Attendance _attendance;

    // 서버에서 받아 둔 보상 표. 다 받기 전에는 없다.
    private AttendanceRewardTable _rewardTable;

    // 앱 복귀 때 달라졌는지 견주려고 들고 있는 직전의 "오늘 받을 수 있는가".
    private bool _lastCanClaim;

    // 출석 상태가 바뀔 때마다 바뀐 상태와 함께 호출되는 이벤트. RedDot과 출석 창이 함께 갱신된다.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 서버에서 보상 표를 다 받았을 때 한 번 호출되는 이벤트. 출석 창이 이때 보상 글을 채운다.
    public event Action OnRewardTableLoaded;

    protected override void OnAwake()
    {
        // 오늘 날짜는 기기 시계에서 읽는다(ADR-1).
        _dateProvider = new DeviceDateProvider();

        // 로그인하지 않았으면 경고를 남기고 로그인 씬을 연다. 씬이 바뀌기 전까지는 처음 출석으로 들고 있는다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다. (AttendanceManager)");
            _attendance = new Attendance();
            _lastCanClaim = _attendance.CanClaim(_dateProvider.Today);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 계정의 저장소를 만들어 저장된 출석을 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);
        _attendance = _repository.Load();
        _lastCanClaim = _attendance.CanClaim(_dateProvider.Today);

        // 보상 표는 기획 에셋이 아니라 게임 서버의 CSV에서 받아 온다.
        _rewardSource = new ServerAttendanceRewardSource(_rewardTableUrl);
        LoadRewardTable();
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

    // 오늘 보상을 받을 수 있는가.
    public bool CanClaim => _attendance != null && _attendance.CanClaim(_dateProvider.Today);

    // 오늘 받을 칸(1~7). 이미 받았으면 없다.
    public int? ClaimableDay => _attendance?.GetClaimableDay(_dateProvider.Today);

    // 체크로 보일 칸 수(0~7).
    public int CheckedCount => _attendance != null ? _attendance.GetCheckedCount(_dateProvider.Today) : 0;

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
        // 한 번의 수령에서 날짜는 한 번만 읽는다(ADR-4).
        DateTime today = _dateProvider.Today;
        if (_attendance == null || !_attendance.TryClaim(today))
        {
            return false;
        }

        // 받은 것으로 적고 저장한 뒤 한 번만 알린다. 저장소가 없으면(로그인 전) 저장하지 않는다.
        _repository?.Save(_attendance);
        _lastCanClaim = _attendance.CanClaim(today);
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아왔을 때만 다시 판정한다(ADR-5).
        if (!hasFocus || _attendance == null)
        {
            return;
        }

        // 받을 수 있는 상태가 달라졌을 때만 한 번 알린다. 같은 날이면 아무것도 하지 않는다.
        bool canClaim = _attendance.CanClaim(_dateProvider.Today);
        if (canClaim == _lastCanClaim)
        {
            return;
        }

        _lastCanClaim = canClaim;
        OnAttendanceChanged?.Invoke(_attendance);
    }
}
