using System;

// 룰렛의 횟수 규칙을 가진 엔티티. 마지막으로 돌린 날의 횟수와 날짜만 들고,
// 판정에 필요한 오늘 날짜와 하루 횟수는 규칙 메서드의 인자로 받는다(ADR-4).
public class Roulette : IReadOnlyRoulette
{
    // 룰렛의 보상 칸 수.
    public const int SlotCount = 6;

    public int UsedCount { get; private set; }
    public DateTime? LastSpinDate { get; private set; }

    public Roulette(int usedCount = 0, DateTime? lastSpinDate = null)
    {
        // 돌린 횟수는 음수가 될 수 없다. 하루 횟수보다 큰 값은 하루 횟수를 줄인 뒤라 있을 수 있어 막지 않는다.
        if (usedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, "돌린 횟수는 0 이상이어야 합니다.");
        }

        // 0회면 돌린 날이 없어야 하고, 1회 이상이면 돌린 날이 있어야 한다.
        if ((usedCount == 0) != (lastSpinDate == null))
        {
            throw new ArgumentException("돌린 횟수가 0인 것과 마지막으로 돌린 날짜가 없는 것은 함께 가야 합니다.", nameof(lastSpinDate));
        }

        // 날짜는 시각을 버리고 날짜만 든다.
        UsedCount = usedCount;
        LastSpinDate = lastSpinDate?.Date;
    }

    public int GetUsedCount(DateTime today)
    {
        // 마지막으로 돌린 날이 오늘이 아니면 오늘은 한 번도 돌리지 않은 것이다.
        return IsSpunOn(today) ? UsedCount : 0;
    }

    public int GetRemainingCount(DateTime today, int dailySpinCount)
    {
        // 하루 횟수를 줄인 뒤 저장값이 더 클 수 있으므로 0에서 멈춘다.
        return Math.Max(0, dailySpinCount - GetUsedCount(today));
    }

    public bool CanSpin(DateTime today, int dailySpinCount)
    {
        // 오늘 남은 횟수가 한 번이라도 있으면 돌릴 수 있다.
        return GetRemainingCount(today, dailySpinCount) >= 1;
    }

    public bool TrySpin(DateTime today, int dailySpinCount)
    {
        // 오늘 남은 횟수가 없으면 돌리지 않는다.
        if (!CanSpin(today, dailySpinCount))
        {
            return false;
        }

        // 오늘 쓴 횟수에 한 번을 더하고 돌린 날을 오늘로 적는다.
        // 어제까지의 횟수는 오늘로 넘어오지 않으므로 GetUsedCount로 다시 센다.
        UsedCount = GetUsedCount(today) + 1;
        LastSpinDate = today.Date;
        return true;
    }

    private bool IsSpunOn(DateTime today)
    {
        // 마지막으로 돌린 날이 그 날과 같으면 그 날 돌린 것이다.
        return LastSpinDate != null && LastSpinDate.Value == today.Date;
    }
}
