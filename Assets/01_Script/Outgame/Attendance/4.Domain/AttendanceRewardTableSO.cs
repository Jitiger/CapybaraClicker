using System.Collections.Generic;
using System.Text;
using UnityEngine;

// 출석 7칸의 보상 기획 값을 담는 테이블 에셋. 표가 지켜야 할 규칙도 여기에 둔다(ADR-2).
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs = new List<AttendanceRewardSpec>();

    public IReadOnlyList<AttendanceRewardSpec> Specs => _specs;

    public static bool TryValidate(AttendanceRewardTableSO table, out string message)
    {
        // 표가 연결되지 않았으면 더 볼 것이 없다.
        if (table == null)
        {
            message = "AttendanceRewardTableSO가 연결되지 않았습니다.";
            return false;
        }

        // 어긴 규칙을 모두 모아 한 번에 알린다.
        List<string> problems = new List<string>();

        // 칸 수는 한 바퀴와 같아야 한다.
        if (table._specs.Count != Attendance.TotalDays)
        {
            problems.Add($"항목 수는 {Attendance.TotalDays}이어야 하는데 {table._specs.Count}입니다.");
        }

        // 1일차부터 7일차까지 한 번씩, 수량은 0보다 크고, 종류는 골드나 젬이어야 한다.
        bool[] found = new bool[Attendance.TotalDays + 1];
        foreach (AttendanceRewardSpec spec in table._specs)
        {
            if (spec == null)
            {
                problems.Add("비어 있는 항목이 있습니다.");
                continue;
            }

            if (spec.Day < 1 || spec.Day > Attendance.TotalDays)
            {
                problems.Add($"일차 {spec.Day}는 1~{Attendance.TotalDays} 밖입니다.");
            }
            else if (found[spec.Day])
            {
                problems.Add($"{spec.Day}일차가 두 번 있습니다.");
            }
            else
            {
                found[spec.Day] = true;
            }

            if (spec.Amount <= 0)
            {
                problems.Add($"{spec.Day}일차의 수량 {spec.Amount}는 0보다 커야 합니다.");
            }

            if (spec.CurrencyType != CurrencyType.Gold && spec.CurrencyType != CurrencyType.Gem)
            {
                problems.Add($"{spec.Day}일차의 종류 {spec.CurrencyType}는 Gold나 Gem이어야 합니다.");
            }
        }

        // 빠진 일차도 알려 준다.
        for (int day = 1; day <= Attendance.TotalDays; day++)
        {
            if (!found[day])
            {
                problems.Add($"{day}일차가 빠졌습니다.");
            }
        }

        // 어긴 것이 없으면 통과다.
        if (problems.Count == 0)
        {
            message = string.Empty;
            return true;
        }

        // 어긴 규칙을 줄마다 적어 돌려준다.
        StringBuilder builder = new StringBuilder("AttendanceRewardTable이 규칙을 어겼습니다.");
        foreach (string problem in problems)
        {
            builder.Append(' ').Append(problem);
        }

        message = builder.ToString();
        return false;
    }

    public Currency GetReward(int day)
    {
        // 이 일차의 보상을 찾아 돌려준다.
        foreach (AttendanceRewardSpec spec in _specs)
        {
            if (spec != null && spec.Day == day)
            {
                return spec.Reward;
            }
        }

        throw new KeyNotFoundException($"{day}일차의 보상이 표에 없습니다.");
    }
}
