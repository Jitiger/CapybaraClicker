using System;

// 룰렛 상태를 읽기만 하는 약속. 화면과 매니저는 이 약속으로만 엔티티를 본다.
public interface IReadOnlyRoulette
{
    // 마지막으로 돌린 날에 돌린 횟수. 한 번도 돌리지 않았으면 0이다.
    int UsedCount { get; }

    // 마지막으로 돌린 날짜. 한 번도 돌리지 않았으면 없다.
    DateTime? LastSpinDate { get; }

    // 그 날에 쓴 횟수. 마지막으로 돌린 날이 그 날이 아니면 0이다.
    int GetUsedCount(DateTime today);

    // 그 날 남은 횟수. 0 아래로는 내려가지 않는다.
    int GetRemainingCount(DateTime today, int dailySpinCount);

    // 그 날 돌릴 수 있는지 답한다.
    bool CanSpin(DateTime today, int dailySpinCount);
}
