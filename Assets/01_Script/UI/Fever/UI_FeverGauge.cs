using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD의 피버 게이지를 그리는 UI 클래스. 막대와 숫자, 피버 띠를 지금 상태에 맞춘다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private GameObject _banner;

    [Header("막대 그림")]
    [SerializeField] private Sprite _chargingSprite;
    [SerializeField] private Sprite _feverSprite;

    private void Start()
    {
        // 상태가 바뀔 때마다 다시 그리도록 구독한다. Update에서 값을 읽지 않는다(ADR-5).
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged += OnFeverChanged;
        }

        // 시작할 때 지금 값으로 한 번 맞춘다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 사라질 때 구독을 푼다. 매니저가 먼저 사라졌을 수 있으니 확인한다.
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= OnFeverChanged;
        }
    }

    private void OnFeverChanged(IReadOnlyFever fever)
    {
        // 바뀐 상태를 매니저가 계산해 주므로 다시 그리기만 한다.
        Refresh();
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 값이 없다.
        if (FeverManager.Instance == null)
        {
            return;
        }

        IReadOnlyFever fever = FeverManager.Instance.Fever;
        if (fever == null)
        {
            return;
        }

        // 막대는 피버 중에 그림이 바뀌고, 채운 양은 비율 그대로 넣는다.
        if (_fill != null)
        {
            _fill.sprite = fever.IsActive ? _feverSprite : _chargingSprite;
            _fill.fillAmount = fever.GaugeRatio;
        }

        // 숫자는 모으는 중에는 비율, 피버 중에는 MAX!다.
        if (_percentText != null)
        {
            _percentText.text = fever.PercentText;
        }

        // 띠는 피버 중에만 켠다.
        if (_banner != null)
        {
            _banner.SetActive(fever.IsActive);
        }
    }
}
