using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 6칸의 보상과 가중치, 하루 무료 횟수를 담는 테이블 에셋.
// 표가 지켜야 할 규칙(ADR-2)까지만 여기에 두고, 가중치로 칸을 뽑는 규칙은 Roulette이 가진다(ADR-6).
[CreateAssetMenu(fileName = "RouletteRewardTable", menuName = "CapybaraClicker/Roulette Reward Table")]
public class RouletteRewardTableSO : ScriptableObject
{
    // 0번 칸부터 5번 칸까지 차례대로 둔다. 자리가 곧 칸 번호이고 Wheel의 Amount0~Amount5와 같은 번호다.
    [SerializeField] private List<RouletteSlot> _slots = new List<RouletteSlot>();

    // 하루에 공짜로 돌릴 수 있는 횟수.
    [SerializeField] private int _dailySpinCount = 3;

    public IReadOnlyList<RouletteSlot> Slots => _slots;

    public int DailySpinCount => _dailySpinCount;

    // 틀린 점을 모두 모아 돌려준다. 비어 있으면 통과다.
    public static IReadOnlyList<string> Validate(RouletteRewardTableSO table)
    {
        List<string> problems = new List<string>();

        // 표가 연결되지 않았으면 더 볼 것이 없다.
        if (table == null)
        {
            problems.Add("RouletteRewardTableSO가 연결되지 않았습니다.");
            return problems;
        }

        // 칸 수는 룰렛의 칸 수와 같아야 한다.
        if (table._slots.Count != Roulette.SlotCount)
        {
            problems.Add($"칸 수는 {Roulette.SlotCount}이어야 하는데 {table._slots.Count}입니다.");
        }

        // 하루 횟수가 한 번도 없으면 룰렛을 돌릴 수 없다.
        if (table._dailySpinCount < 1)
        {
            problems.Add($"하루 횟수 {table._dailySpinCount}는 1 이상이어야 합니다.");
        }

        // 칸마다 개수와 가중치는 0보다 크고, 종류는 골드나 젬이어야 한다.
        for (int index = 0; index < table._slots.Count; index++)
        {
            RouletteSlot slot = table._slots[index];

            if (slot == null)
            {
                problems.Add($"{index}번 칸이 비어 있습니다.");
                continue;
            }

            if (slot.Amount <= 0 || double.IsNaN(slot.Amount) || double.IsInfinity(slot.Amount))
            {
                problems.Add($"{index}번 칸의 개수 {slot.Amount}는 0보다 큰 수여야 합니다.");
            }

            if (slot.Weight <= 0)
            {
                problems.Add($"{index}번 칸의 가중치 {slot.Weight}는 0보다 커야 합니다.");
            }

            if (slot.Type != CurrencyType.Gold && slot.Type != CurrencyType.Gem)
            {
                problems.Add($"{index}번 칸의 종류 {slot.Type}는 Gold나 Gem이어야 합니다.");
            }
        }

        return problems;
    }

    // index(0~5)번 칸의 기획 값.
    public RouletteSlot GetSlot(int index)
    {
        // 표에 없는 칸은 물어볼 수 없다.
        if (index < 0 || index >= _slots.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, $"칸 번호는 0~{_slots.Count - 1}이어야 합니다.");
        }

        return _slots[index];
    }
}
