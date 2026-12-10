using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 피버 배수를 곱한 대미지만큼 골드를 올리고 피드백을 모두 재생한다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 같은 오브젝트의 FeedbackContainer를 담아 둔다.
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (clickInfo.Damage <= 0)
        {
            return;
        }

        // 피버 배수를 충전보다 먼저 읽는다. 게이지를 가득 채우는 클릭은 평소 대미지여야 한다(피버 ADR-3).
        double multiplier = FeverManager.Instance != null ? FeverManager.Instance.Fever.DamageMultiplier : 1d;

        // 배수를 곱한 클릭 정보를 새로 만든다. 골드와 연출이 같은 값을 쓴다(피버 ADR-1).
        ClickInfo multiplied = new ClickInfo(clickInfo.Damage * multiplier, clickInfo.HitPosition, clickInfo.ClickType);

        // 곱한 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, multiplied.Damage));

        // 손으로 누른 클릭만 피버 게이지를 채운다(피버 ADR-2).
        if (clickInfo.ClickType == ClickType.Manual && FeverManager.Instance != null)
        {
            FeverManager.Instance.TryCharge();
        }

        // 붙어 있는 피드백을 모두 재생한다.
        _feedbackContainer.PlayAll(multiplied);
    }
}
