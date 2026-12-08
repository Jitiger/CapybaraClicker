using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 상태를 들고, 접속을 기록하고 보상을 받은 것으로 적는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private const string LoginSceneName = "LoginScene";

    // 일차를 그대로 번호로 쓰려고 0번은 비워 둔다.
    private readonly Currency[] _rewards = new Currency[Attendance.TotalDays + 1];

    private IAttendanceRepository _repository;

    private Attendance _attendance;

    // 출석 상태가 바뀔 때마다 바뀐 뒤의 상태를 담아 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 지금 출석 상태를 읽기 전용으로 내보낸다.
    public IReadOnlyAttendance State => _attendance;

    protected override void OnAwake()
    {
        // 테이블의 줄마다 일차별 보상을 담는다.
        CreateRewards();

        // 로그인하지 않았으면 경고를 남기고 로그인 씬을 연다. 씬이 바뀌기 전까지는 빈 기록으로 둔다.
        if (AccountManager.Instance == null || !AccountManager.Instance.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다. (AttendanceManager)");
            _attendance = new Attendance(AttendanceRecord.Empty);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 계정의 저장소를 만들고 저장된 기록을 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(AccountManager.Instance.Email);
        _attendance = new Attendance(_repository.Load());

        // 오늘 접속을 기록한다. 날짜가 바뀌었으면 다음 칸이 열리거나 1일차로 돌아간다.
        if (_attendance.Visit(DateTime.Now))
        {
            SaveAndNotify();
        }
    }

    public Currency GetReward(int day)
    {
        // 없는 일차를 물으면 무엇이 잘못됐는지 알린다.
        if (day < 1 || day > Attendance.TotalDays)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{Attendance.TotalDays}이어야 합니다.");
        }

        return _rewards[day];
    }

    public bool TryClaimAll()
    {
        // 받을 칸이 없으면 아무것도 바꾸지 않는다.
        if (!_attendance.TryClaimAll())
        {
            return false;
        }

        // 바뀐 기록을 저장하고 구독자에게 알린다.
        SaveAndNotify();
        return true;
    }

    private void CreateRewards()
    {
        // 테이블이 연결되지 않았으면 시작할 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 줄마다 일차 자리에 보상을 담는다. 범위를 벗어나거나 겹친 일차는 모아 둔다.
        List<int> invalid = new List<int>();
        List<int> duplicated = new List<int>();
        bool[] filled = new bool[Attendance.TotalDays + 1];
        foreach (AttendanceRewardSpec spec in _rewardTable.Specs)
        {
            if (spec.Day < 1 || spec.Day > Attendance.TotalDays)
            {
                invalid.Add(spec.Day);
                continue;
            }

            if (filled[spec.Day])
            {
                duplicated.Add(spec.Day);
                continue;
            }

            _rewards[spec.Day] = spec.Reward;
            filled[spec.Day] = true;
        }

        // 빠진 일차를 모은다.
        List<int> missing = new List<int>();
        for (int day = 1; day <= Attendance.TotalDays; day++)
        {
            if (!filled[day])
            {
                missing.Add(day);
            }
        }

        // 1일차부터 마지막 일차까지 한 번씩 있지 않으면 무엇이 문제인지 알린다.
        if (invalid.Count > 0 || duplicated.Count > 0 || missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"AttendanceRewardTable에는 1~{Attendance.TotalDays}일차가 한 번씩 있어야 합니다. 빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}], 범위 밖: [{string.Join(", ", invalid)}]");
        }
    }

    private void SaveAndNotify()
    {
        // 바뀐 기록을 저장하고 구독자에게 알린다. 저장소가 없으면(로그인 전) 저장하지 않는다.
        _repository?.Save(_attendance.ToRecord());
        OnAttendanceChanged?.Invoke(_attendance);
    }
}
