using System;

// 저장소가 읽고 적는 출석 기록 한 줄. 마지막으로 출석한 날짜와 지금 일차, 받은 일차를 한 값으로 묶는다.
public readonly struct AttendanceRecord
{
    // 아직 한 번도 출석하지 않은 기록.
    public static AttendanceRecord Empty => new AttendanceRecord(null, 1, 0);

    // 마지막으로 출석한 날짜. 한 번도 출석하지 않았으면 null이다.
    public DateTime? LastVisitDate { get; }

    // 지금 열려 있는 일차. 1일차부터 마지막 일차까지다.
    public int CurrentDay { get; }

    // 보상을 받은 마지막 일차. 하나도 받지 않았으면 0이다.
    public int ClaimedDay { get; }

    public AttendanceRecord(DateTime? lastVisitDate, int currentDay, int claimedDay)
    {
        // 일차는 1일차부터 마지막 일차까지만 있다.
        if (currentDay < 1 || currentDay > Attendance.TotalDays)
        {
            throw new ArgumentOutOfRangeException(nameof(currentDay), currentDay, $"일차는 1~{Attendance.TotalDays}이어야 합니다.");
        }

        // 아직 열리지 않은 칸을 받을 수는 없다.
        if (claimedDay < 0 || claimedDay > currentDay)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedDay), claimedDay, $"받은 일차는 0~{currentDay}이어야 합니다.");
        }

        // 날짜만 쓰고 시각은 버린다. 같은 날인지만 보면 되기 때문이다.
        LastVisitDate = lastVisitDate?.Date;
        CurrentDay = currentDay;
        ClaimedDay = claimedDay;
    }
}
