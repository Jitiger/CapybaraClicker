using System.Collections.Generic;
using UnityEngine;

// 출석 7칸의 기획 값(AttendanceRewardSpec) 목록을 담는 테이블 에셋.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs = new List<AttendanceRewardSpec>();

    public IReadOnlyList<AttendanceRewardSpec> Specs => _specs;
}
