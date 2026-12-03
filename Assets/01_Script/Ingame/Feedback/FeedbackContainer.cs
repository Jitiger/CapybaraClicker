using UnityEngine;

// 자식에 붙은 IFeedback을 모두 모아 한 번에 재생하는 클래스.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자식까지 붙은 피드백을 한 번 모아 둔다.
        _feedbacks = GetComponentsInChildren<IFeedback>(true);
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 모은 피드백을 차례로 재생한다.
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.PlayFeedback(clickInfo);
        }
    }
}
