using System.Collections.Generic;
using UnityEngine;

// 출석 7칸의 보상 기획 값을 담는 테이블 에셋. 서버가 보상표를 주지 못할 때만 쓰는 대비책이다.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    // 1일차부터 7일차까지 차례대로 둔다. 자리가 곧 칸 번호다.
    [SerializeField] private List<AttendanceRewardSpec> _rewards = new List<AttendanceRewardSpec>();

    public IReadOnlyList<AttendanceRewardSpec> Rewards => _rewards;

    // 적어 둔 기획 값을 보상 표로 바꾼다. 표가 지켜야 할 규칙은 AttendanceRewardTable이 검사한다.
    public AttendanceRewardTable ToTable()
    {
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach (AttendanceRewardSpec spec in _rewards)
        {
            // 비어 있는 칸은 그대로 넘겨 표 검사에서 걸리게 한다.
            rewards.Add(spec == null ? null : spec.ToReward());
        }

        return new AttendanceRewardTable(rewards);
    }
}
