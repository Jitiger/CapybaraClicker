using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고 피드백을 모두 재생한다.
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

        // 대미지만큼 골드를 올린다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, clickInfo.Damage));

        // 붙어 있는 피드백을 모두 재생한다.
        _feedbackContainer.PlayAll(clickInfo);
    }
}
