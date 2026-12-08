using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 상태를 들고 저장하며, 오늘 날짜로 계산한 값을 화면에 내어 주는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private const string LoginSceneName = "LoginScene";

    private IAttendanceRepository _repository;
    private IDateProvider _dateProvider;
    private Attendance _attendance;

    // 앱 복귀 때 달라졌는지 견주려고 들고 있는 직전의 "오늘 받을 수 있는가".
    private bool _lastCanClaim;

    // 출석 상태가 바뀔 때마다 바뀐 상태와 함께 호출되는 이벤트. RedDot과 출석 창이 함께 갱신된다.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    protected override void OnAwake()
    {
        // 보상 표가 규칙을 어겼으면 시작할 수 없다(ADR-2). 틀린 점은 모아 한 번에 알린다.
        IReadOnlyList<string> problems = AttendanceRewardTableSO.Validate(_rewardTable);
        if (problems.Count > 0)
        {
            throw new InvalidOperationException("AttendanceRewardTable이 규칙을 어겼습니다. " + string.Join(" ", problems));
        }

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
    }

    // 지금 들고 있는 출석 상태. 읽기만 할 수 있다.
    public IReadOnlyAttendance Current => _attendance;

    // 오늘 보상을 받을 수 있는가.
    public bool CanClaim => _attendance != null && _attendance.CanClaim(_dateProvider.Today);

    // 오늘 받을 칸(1~7). 이미 받았으면 없다.
    public int? ClaimableDay => _attendance?.GetClaimableDay(_dateProvider.Today);

    // 체크로 보일 칸 수(0~7).
    public int CheckedCount => _attendance != null ? _attendance.GetCheckedCount(_dateProvider.Today) : 0;

    public Currency GetReward(int day)
    {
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
