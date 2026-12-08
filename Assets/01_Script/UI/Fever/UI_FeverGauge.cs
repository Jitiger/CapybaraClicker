using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 게이지 화면. 변경 이벤트가 올 때마다 Fill, Percent, Banner를 지금 상태에 맞춘다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percent;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _normalFillSprite;
    [SerializeField] private Sprite _feverFillSprite;

    private void Start()
    {
        // 상태가 바뀔 때마다 다시 그리도록 구독한다.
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
        // 바뀐 상태로 다시 그린다.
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

        // 채운 비율과 피버 여부에 맞는 그림을 넣는다.
        if (_fill != null)
        {
            _fill.fillAmount = fever.GaugeRatio;
            _fill.sprite = fever.IsActive ? _feverFillSprite : _normalFillSprite;
        }

        // 게이지 글자를 적는다.
        if (_percent != null)
        {
            _percent.text = fever.PercentText;
        }

        // 피버 중에만 배너를 켠다.
        if (_banner != null)
        {
            _banner.SetActive(fever.IsActive);
        }
    }
}
