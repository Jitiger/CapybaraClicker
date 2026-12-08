using System;

// 출석의 규칙을 가진 엔티티. 받은 칸 수와 마지막 수령 날짜만 들고,
// 판정에 필요한 오늘 날짜는 규칙 메서드의 인자로 받는다(ADR-4).
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수.
    public const int TotalDays = 7;

    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수는 0부터 한 바퀴까지만 있을 수 있다.
        if (claimedCount < 0 || claimedCount > TotalDays)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{TotalDays}이어야 합니다.");
        }

        // 0칸이면 받은 날이 없어야 하고, 1칸 이상이면 받은 날이 있어야 한다.
        if ((claimedCount == 0) != (lastClaimDate == null))
        {
            throw new ArgumentException("받은 칸 수가 0인 것과 마지막 수령 날짜가 없는 것은 함께 가야 합니다.", nameof(lastClaimDate));
        }

        // 날짜는 시각을 버리고 날짜만 든다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    // 한 번도 받지 않은 처음 출석 상태.
    public static Attendance Empty => new Attendance(0, null);

    public bool IsClaimedToday(DateTime today)
    {
        // 마지막으로 받은 날이 오늘과 같은 날이면 오늘 이미 받은 것이다.
        return LastClaimDate != null && LastClaimDate.Value == today.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 오늘 받지 않았으면 받을 수 있다. 과거 날짜인지는 따지지 않는다(시계 조작은 막지 않는다).
        return !IsClaimedToday(today);
    }

    public int GetTodayDay(DateTime today)
    {
        // 오늘 이미 받았으면 오늘 받을 칸이 없다.
        if (!CanClaim(today))
        {
            return 0;
        }

        // 7칸을 다 받았으면 다음은 1일차로 돌아간다.
        return ClaimedCount % TotalDays + 1;
    }

    public int GetCheckedCount(DateTime today)
    {
        // 한 바퀴를 다 받고 날이 바뀌었으면 새 바퀴라 체크를 비워 보인다. 비운 것은 저장하지 않는다.
        if (ClaimedCount == TotalDays && !IsClaimedToday(today))
        {
            return 0;
        }

        return ClaimedCount;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 이미 받았으면 두 번째 수령은 막는다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 다음 칸으로 올리고 받은 날을 오늘로 적는다.
        ClaimedCount = ClaimedCount % TotalDays + 1;
        LastClaimDate = today.Date;
        return true;
    }
}
