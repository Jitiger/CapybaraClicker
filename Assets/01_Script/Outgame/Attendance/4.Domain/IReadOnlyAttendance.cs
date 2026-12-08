using System;

// 출석 상태를 읽기만 하는 약속. 화면과 매니저는 이 약속으로만 엔티티를 본다.
public interface IReadOnlyAttendance
{
    // 지금 바퀴에서 받은 칸 수. 0~7.
    int ClaimedCount { get; }

    // 마지막으로 보상을 받은 날짜. 한 번도 받지 않았으면 없다.
    DateTime? LastClaimDate { get; }

    // 오늘 이미 받았는지 답한다.
    bool IsClaimedToday(DateTime today);

    // 오늘 받을 수 있는지 답한다.
    bool CanClaim(DateTime today);

    // 오늘 받을 칸(1~7). 이미 받았으면 0이다.
    int GetTodayDay(DateTime today);

    // 체크로 보일 칸 수(0~7).
    int GetCheckedCount(DateTime today);
}
