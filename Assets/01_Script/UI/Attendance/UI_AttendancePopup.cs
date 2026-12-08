using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 그리는 UI 클래스. 칸 일곱 개와 수령 버튼, 안내 문구를 지금 상태에 맞춘다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private GameObject[] _effects;

    // 오늘 받을 수 있을 때 보여 주는 문구.
    private const string ReadyMessage = "오늘 출석 보상을 받으세요.";

    // 오늘 이미 받았을 때 보여 주는 문구.
    private const string ClaimedMessage = "오늘 보상을 받았어요. 내일 또 오세요!";

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    // Start가 끝나기 전에는 갱신하지 않으려고 둔 표시.
    private bool _isReady;

    private void Awake()
    {
        // 이번에는 수령 연출을 넣지 않으므로 프리팹에 켜져 있던 것을 끈다(ADR-7).
        HideEffects();
    }

    private void Start()
    {
        // 버튼 누름을 코드에서 잇는다. 프리팹에는 연결이 비어 있다.
        if (_claimButton != null)
        {
            _claimButton.onClick.AddListener(OnClaimButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Close);
        }

        // 상태가 바뀔 때마다 다시 그리도록 구독한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
        }

        // 칸의 보상 글은 데이터 에셋의 값으로 덮어쓴다. 프리팹에 박힌 임시 글은 믿지 않는다.
        SetRewardTexts();

        // 처음 열릴 때 지금 값으로 한 번 맞춘다.
        _isReady = true;
        Refresh();
    }

    private void OnEnable()
    {
        // 닫아 둔 사이 날짜가 바뀌었을 수 있으므로 열릴 때마다 지금 값으로 다시 맞춘다.
        if (_isReady)
        {
            Refresh();
        }
    }

    private void OnDestroy()
    {
        // 사라질 때 구독을 푼다. 매니저가 먼저 사라졌을 수 있으니 확인한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    public void Open()
    {
        // 창을 켠다. 켜지는 순간 OnEnable이 지금 값으로 다시 맞춘다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void OnClaimButtonClicked()
    {
        // 수령은 UseCase에 넘기기만 한다. 화면은 변경 이벤트로 갱신된다.
        _claimUseCase.Execute();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 바뀐 상태를 매니저가 다시 계산해 주므로 다시 그리기만 한다.
        Refresh();
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 값이 없다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 체크로 보일 칸 수와 오늘 받을 칸을 매니저에게서 받는다. 화면은 날짜를 모른다(ADR-3).
        int checkedCount = AttendanceManager.Instance.CheckedCount;
        int? claimableDay = AttendanceManager.Instance.ClaimableDay;

        // 칸마다 받음·오늘 받을 칸·대기 가운데 하나로 맞춘다.
        if (_slots != null)
        {
            foreach (UI_AttendanceSlot slot in _slots)
            {
                if (slot != null)
                {
                    slot.SetState(slot.Day <= checkedCount, slot.Day == claimableDay);
                }
            }
        }

        // 받을 수 있을 때만 버튼을 누를 수 있다.
        bool canClaim = _claimUseCase.CanExecute();
        if (_claimButton != null)
        {
            _claimButton.interactable = canClaim;
        }

        // 문구도 같은 때에 함께 바꾼다.
        if (_messageText != null)
        {
            _messageText.text = canClaim ? ReadyMessage : ClaimedMessage;
        }
    }

    private void SetRewardTexts()
    {
        // 칸마다 자기 일차의 보상을 적는다.
        if (_slots == null || AttendanceManager.Instance == null)
        {
            return;
        }

        foreach (UI_AttendanceSlot slot in _slots)
        {
            if (slot != null)
            {
                slot.SetReward(AttendanceManager.Instance.GetReward(slot.Day));
            }
        }
    }

    private void HideEffects()
    {
        // 창에 붙은 연출과 칸마다의 연출을 모두 끈다.
        if (_effects != null)
        {
            foreach (GameObject effect in _effects)
            {
                if (effect != null)
                {
                    effect.SetActive(false);
                }
            }
        }

        if (_slots == null)
        {
            return;
        }

        foreach (UI_AttendanceSlot slot in _slots)
        {
            if (slot != null)
            {
                slot.HideEffects();
            }
        }
    }
}
