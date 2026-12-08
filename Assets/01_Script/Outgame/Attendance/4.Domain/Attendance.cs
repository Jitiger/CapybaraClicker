using System;

// 7칸 출석의 지금 상태를 들고, 접속과 수령으로 상태를 바꾸는 엔티티.
// 출석은 「접속한 날짜」로 센다. 어제 접속했으면 연속이 이어져 다음 칸이 열리고,
// 하루라도 건너뛰면 1일차로 돌아간다. 받지 못한 보상은 연속이 이어지는 동안 쌓인다.
public class Attendance : IReadOnlyAttendance
{
    public const int TotalDays = 7;

    // 마지막으로 출석한 날짜. 한 번도 출석하지 않았으면 null이다.
    public DateTime? LastVisitDate { get; private set; }

    public int CurrentDay { get; private set; }

    public int ClaimedDay { get; private set; }

    // 받은 일차가 열린 일차보다 적으면 받을 것이 남아 있다.
    public bool HasUnclaimed => ClaimedDay < CurrentDay;

    public Attendance(AttendanceRecord record)
    {
        // 기록은 만들어질 때 이미 규칙을 검사했으므로 그대로 받는다.
        LastVisitDate = record.LastVisitDate;
        CurrentDay = record.CurrentDay;
        ClaimedDay = record.ClaimedDay;
    }

    public bool IsClaimed(int day)
    {
        // 받은 일차까지는 모두 받은 칸이다.
        return day >= 1 && day <= ClaimedDay;
    }

    public bool IsReady(int day)
    {
        // 열렸지만 아직 받지 않은 칸이다.
        return day > ClaimedDay && day <= CurrentDay;
    }

    // 오늘 접속을 기록한다. 상태가 바뀌었으면 true를 돌려준다.
    public bool Visit(DateTime now)
    {
        // 시각은 버리고 날짜만 쓴다.
        DateTime today = now.Date;

        // 처음 접속이면 1일차부터 시작한다.
        if (LastVisitDate == null)
        {
            LastVisitDate = today;
            CurrentDay = 1;
            ClaimedDay = 0;
            return true;
        }

        // 오늘 이미 출석했으면 아무것도 바뀌지 않는다.
        if (LastVisitDate.Value == today)
        {
            return false;
        }

        // 기기 시간을 과거로 돌렸으면 출석으로 세지 않는다. 날짜를 되돌려 보상을 다시 받는 일을 막는다.
        if (today < LastVisitDate.Value)
        {
            return false;
        }

        // 어제 출석했으면 연속이 이어지고, 하루라도 건너뛰었으면 1일차로 돌아간다.
        if (today == LastVisitDate.Value.AddDays(1))
        {
            Advance();
        }
        else
        {
            CurrentDay = 1;
            ClaimedDay = 0;
        }

        LastVisitDate = today;
        return true;
    }

    // 열려 있는 칸 중 아직 받지 않은 것을 모두 받은 것으로 적는다. 받을 것이 없으면 false를 돌려준다.
    public bool TryClaimAll()
    {
        // 받을 칸이 없으면 아무것도 바꾸지 않는다.
        if (!HasUnclaimed)
        {
            return false;
        }

        // 열린 일차까지 모두 받은 것으로 적는다.
        ClaimedDay = CurrentDay;
        return true;
    }

    // 지금 상태를 저장소가 적을 수 있는 기록 한 줄로 만든다.
    public AttendanceRecord ToRecord()
    {
        return new AttendanceRecord(LastVisitDate, CurrentDay, ClaimedDay);
    }

    private void Advance()
    {
        // 마지막 일차까지 전부 받았으면 다음 주기를 1일차부터 다시 시작한다.
        if (CurrentDay >= TotalDays && ClaimedDay >= TotalDays)
        {
            CurrentDay = 1;
            ClaimedDay = 0;
            return;
        }

        // 마지막 일차인데 받지 않은 칸이 남았으면 그 자리에서 기다린다. 쌓인 보상이 사라지지 않게 한다.
        if (CurrentDay >= TotalDays)
        {
            return;
        }

        // 다음 칸을 연다.
        CurrentDay++;
    }
}
