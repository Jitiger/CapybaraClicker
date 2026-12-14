// 출석 기록과 보상 지급을 이어 주는 UseCase. 매니저끼리 직접 부르지 않게 사이에 둔다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 두 매니저가 모두 있고, 줄 보상을 알고, 오늘 받을 수 있을 때만 수령할 수 있다.
        return AttendanceManager.Instance != null
            && CurrencyManager.Instance != null
            && AttendanceManager.Instance.IsRewardTableReady
            && AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 하지 않는다.
        if (!CanExecute())
        {
            return false;
        }

        // 기록하면 오늘 받을 칸이 바뀌므로, 줄 보상은 기록하기 전에 읽어 둔다.
        int? claimableDay = AttendanceManager.Instance.ClaimableDay;
        if (claimableDay == null)
        {
            return false;
        }

        Currency reward = AttendanceManager.Instance.GetReward(claimableDay.Value);

        // 먼저 받은 것으로 적고 저장한다. 저장이 끝난 뒤에 주어야 같은 보상을 두 번 받지 않는다.
        if (!AttendanceManager.Instance.TryClaim())
        {
            return false;
        }

        // 읽어 둔 보상을 준다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
