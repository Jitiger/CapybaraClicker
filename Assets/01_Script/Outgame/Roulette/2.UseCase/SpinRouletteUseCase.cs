// 룰렛 횟수 기록과 보상 지급을 이어 주는 UseCase. 매니저끼리 직접 부르지 않게 사이에 둔다(ADR-8).
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        // 두 매니저가 모두 있고 오늘 돌릴 수 있을 때만 돌릴 수 있다.
        return RouletteManager.Instance != null
            && CurrencyManager.Instance != null
            && RouletteManager.Instance.CanSpin;
    }

    public bool Execute(out int slotIndex)
    {
        // 돌릴 수 없으면 아무것도 하지 않는다. 당첨 칸도 없다.
        slotIndex = -1;
        if (!CanExecute())
        {
            return false;
        }

        // 횟수를 적기 전에 당첨 칸을 먼저 뽑고 줄 보상을 읽어 둔다.
        int pickedIndex = RouletteManager.Instance.PickSlotIndex();
        Currency reward = RouletteManager.Instance.GetSlot(pickedIndex).ToCurrency();

        // 먼저 돌린 것으로 적고 저장한다. 저장이 끝난 뒤에 주어야 같은 보상을 두 번 받지 않는다.
        if (!RouletteManager.Instance.TrySpin())
        {
            return false;
        }

        // 읽어 둔 보상을 준다.
        CurrencyManager.Instance.Add(reward);

        // 화면은 이 칸 번호로 회전 연출을 시작한다.
        slotIndex = pickedIndex;
        return true;
    }
}
