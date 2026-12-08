// 출석 보상을 받는 일(받은 것으로 적기 + 재화 더하기)을 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 아직 받지 않은 칸이 있을 때만 받을 수 있다.
        return AttendanceManager.Instance.State.HasUnclaimed;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 바꾸지 않고 끝낸다.
        if (!CanExecute())
        {
            return false;
        }

        // 적기 전에 받을 일차의 범위를 구해 둔다.
        IReadOnlyAttendance state = AttendanceManager.Instance.State;
        int firstDay = state.ClaimedDay + 1;
        int lastDay = state.CurrentDay;

        // 먼저 받은 것으로 적고 저장한다. 저장이 끝난 뒤에 주어야 같은 보상을 두 번 받지 않는다.
        if (!AttendanceManager.Instance.TryClaimAll())
        {
            return false;
        }

        // 받은 칸마다 보상을 잔액에 더한다.
        for (int day = firstDay; day <= lastDay; day++)
        {
            CurrencyManager.Instance.Add(AttendanceManager.Instance.GetReward(day));
        }

        return true;
    }
}
