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

    // 서버 시각을 받는 중일 때 보여 주는 문구.
    private const string SyncingMessage = "서버 시간을 확인하고 있어요.";

    // 서버 시각을 받지 못했을 때 보여 주는 문구.
    private const string SyncFailedMessage = "서버 시간을 확인하지 못해 보상을 받을 수 없어요.";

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
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
        _closeButton.onClick.AddListener(Close);

        // 상태가 바뀔 때마다 다시 그리도록 구독한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
            AttendanceManager.Instance.OnRewardTableLoaded += OnRewardTableLoaded;
        }

        // 칸의 보상 글은 서버에서 받은 표의 값으로 덮어쓴다. 프리팹에 박힌 임시 글은 믿지 않는다.
        // 아직 못 받았으면 다 받은 뒤 OnRewardTableLoaded에서 채운다.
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
            AttendanceManager.Instance.OnRewardTableLoaded -= OnRewardTableLoaded;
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
        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.SetState(slot.Day <= checkedCount, slot.Day == claimableDay);
        }

        // 받을 수 있을 때만 버튼을 누를 수 있다.
        bool canClaim = _claimUseCase.CanExecute();
        _claimButton.interactable = canClaim;

        // 문구도 같은 때에 함께 바꾼다. 서버 시각을 아직 모르면 그 이유를 먼저 보여 준다.
        _messageText.text = GetMessage(canClaim);
    }

    private string GetMessage(bool canClaim)
    {
        // 1. 서버 시각을 받지 못했으면 받을 수 없는 이유를 보여 준다.
        if (AttendanceManager.Instance.HasClockSyncFailed)
        {
            return SyncFailedMessage;
        }

        // 2. 아직 받는 중이면 기다려 달라고 보여 준다.
        if (!AttendanceManager.Instance.IsClockSynced)
        {
            return SyncingMessage;
        }

        // 3. 서버 날짜로 판정한 결과를 보여 준다.
        return canClaim ? ReadyMessage : ClaimedMessage;
    }

    private void OnRewardTableLoaded()
    {
        // 서버에서 보상 표가 늦게 왔다. 보상 글을 채우고 수령 버튼도 다시 판정한다.
        SetRewardTexts();
        Refresh();
    }

    private void SetRewardTexts()
    {
        // 칸마다 자기 일차의 보상을 적는다. 표를 아직 못 받았으면 프리팹의 글을 그대로 둔다.
        if (AttendanceManager.Instance == null || !AttendanceManager.Instance.IsRewardTableReady)
        {
            return;
        }

        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.SetReward(AttendanceManager.Instance.GetReward(slot.Day));
        }
    }

    private void HideEffects()
    {
        // 창에 붙은 연출과 칸마다의 연출을 모두 끈다.
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(false);
        }

        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.HideEffects();
        }
    }
}
