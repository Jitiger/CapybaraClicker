// 출석 상태를 읽기만 하는 약속. 상태를 바꾸는 일은 AttendanceManager만 한다.
public interface IReadOnlyAttendance
{
    // 지금 열려 있는 일차.
    int CurrentDay { get; }

    // 보상을 받은 마지막 일차.
    int ClaimedDay { get; }

    // 아직 받지 않은 칸이 있으면 true다.
    bool HasUnclaimed { get; }

    // 이 일차의 보상을 이미 받았으면 true다.
    bool IsClaimed(int day);

    // 이 일차가 열렸는데 아직 받지 않았으면 true다.
    bool IsReady(int day);
}
