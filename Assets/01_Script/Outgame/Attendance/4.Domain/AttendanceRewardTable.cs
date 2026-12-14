using System;
using System.Collections.Generic;

// 출석 7칸의 보상 표. 어디서 받아 왔는지는 모르고, 표가 지켜야 할 규칙만 안다(ADR-2).
public class AttendanceRewardTable
{
    // 1일차부터 7일차까지 차례대로 둔다. 자리가 곧 칸 번호다.
    private readonly List<AttendanceReward> _rewards;

    public AttendanceRewardTable(IEnumerable<AttendanceReward> rewards)
    {
        // 받은 목록을 그대로 들지 않고 따로 담는다. 밖에서 고쳐도 표는 바뀌지 않는다.
        _rewards = rewards == null ? new List<AttendanceReward>() : new List<AttendanceReward>(rewards);
    }

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    // 틀린 점을 모두 모아 돌려준다. 비어 있으면 통과다.
    public static IReadOnlyList<string> Validate(AttendanceRewardTable table)
    {
        List<string> problems = new List<string>();

        // 표를 아직 못 받았으면 더 볼 것이 없다.
        if (table == null)
        {
            problems.Add("출석 보상표를 받지 못했습니다.");
            return problems;
        }

        // 칸 수는 한 바퀴와 같아야 한다.
        if (table._rewards.Count != Attendance.DayCount)
        {
            problems.Add($"항목 수는 {Attendance.DayCount}이어야 하는데 {table._rewards.Count}입니다.");
        }

        // 칸마다 수량은 0보다 크고, 종류는 골드나 젬이어야 한다.
        for (int index = 0; index < table._rewards.Count; index++)
        {
            int day = index + 1;
            AttendanceReward reward = table._rewards[index];

            if (reward == null)
            {
                problems.Add($"{day}일차 항목이 비어 있습니다.");
                continue;
            }

            if (reward.Amount <= 0 || double.IsNaN(reward.Amount) || double.IsInfinity(reward.Amount))
            {
                problems.Add($"{day}일차의 수량 {reward.Amount}는 0보다 큰 수여야 합니다.");
            }

            if (reward.Type != CurrencyType.Gold && reward.Type != CurrencyType.Gem)
            {
                problems.Add($"{day}일차의 종류 {reward.Type}는 Gold나 Gem이어야 합니다.");
            }
        }

        return problems;
    }

    // day(1~7)칸의 보상.
    public Currency GetReward(int day)
    {
        // 표에 없는 칸은 물어볼 수 없다.
        if (day < 1 || day > Attendance.DayCount || day > _rewards.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"칸 번호는 1~{Attendance.DayCount}이어야 하고 표에 그 칸이 있어야 합니다. (표 항목 수: {_rewards.Count})");
        }

        return _rewards[day - 1].ToCurrency();
    }
}
