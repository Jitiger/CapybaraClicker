using UnityEngine;

// 일정한 간격으로 카피바라를 자동으로 때리는 오리 클래스.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        // 씬에서 카피바라를 한 번 찾아 담아 둔다.
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 카피바라가 없으면 아무것도 하지 않는다.
        if (_capybara == null)
        {
            return;
        }

        // 흐른 시간을 모은다.
        _elapsed += Time.deltaTime;

        // 간격에 닿지 않았으면 끝낸다.
        if (_elapsed < _interval)
        {
            return;
        }

        // 시간을 0으로 돌리고 자동 파워만큼 때린다.
        _elapsed = 0f;
        _capybara.Hit(new ClickInfo(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto));
    }
}
