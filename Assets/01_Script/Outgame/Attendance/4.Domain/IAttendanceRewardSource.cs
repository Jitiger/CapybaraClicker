using System.Threading.Tasks;

// 출석 보상 표를 어딘가에서 받아 오는 약속. 어디서 어떻게 받는지는 5.Repository가 정한다.
public interface IAttendanceRewardSource
{
    // 보상 표를 받아 돌려준다. 받지 못하면 예외를 낸다.
    Task<AttendanceRewardTable> LoadAsync();
}
