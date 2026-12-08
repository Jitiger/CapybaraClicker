using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업 전체를 그리고, 수령 버튼을 ClaimAttendanceUseCase와 잇는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private GraphicRaycaster _raycaster;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    // 팝업이 열려 있으면 true다.
    public bool IsOpen => _canvas != null && _canvas.enabled;

    private void Awake()
    {
        // 씬이 시작하자마자 팝업이 보이지 않도록 먼저 닫아 둔다.
        SetVisible(false);
    }

    private void Start()
    {
        // 두 버튼의 클릭을 구독한다.
        if (_claimButton != null)
        {
            _claimButton.onClick.AddListener(OnClaimButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Close);
        }

        // 출석 상태가 바뀔 때 다시 그리도록 구독한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

        // 칸마다 기획 값의 보상을 한 번 적는다. 보상은 게임 도중에 바뀌지 않는다.
        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.SetReward(AttendanceManager.Instance.GetReward(slot.Day));
        }

        // 지금 상태로 한 번 그린다.
        Refresh();

        // 받지 않은 보상이 있으면 들어오자마자 연다.
        if (AttendanceManager.Instance.State.HasUnclaimed)
        {
            Open();
        }
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 출석 상태 변경 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
    }

    public void Open()
    {
        // 열기 전에 지금 상태로 맞춰 그린다.
        Refresh();
        SetVisible(true);
    }

    public void Close()
    {
        // 팝업만 숨긴다. 상태는 그대로 둔다.
        SetVisible(false);
    }

    private void OnClaimButtonClicked()
    {
        // 수령은 유스케이스에 맡긴다. 성공하면 이벤트로 다시 그려진다.
        int firstDay = AttendanceManager.Instance.State.ClaimedDay + 1;
        int lastDay = AttendanceManager.Instance.State.CurrentDay;
        if (!_claimUseCase.Execute())
        {
            return;
        }

        // 몇 칸을 받았는지 안내 글에 보인다. 다시 그린 뒤라 마지막에 적는다.
        SetMessage(firstDay == lastDay
            ? $"{lastDay}일차 보상을 받았어요!"
            : $"{firstDay}~{lastDay}일차 보상을 받았어요!");
    }

    private void OnAttendanceChanged(IReadOnlyAttendance state)
    {
        // 상태가 바뀌었으니 칸과 버튼을 다시 그린다.
        Refresh();
    }

    private void Refresh()
    {
        // 지금 상태를 읽는다.
        IReadOnlyAttendance state = AttendanceManager.Instance.State;

        // 칸마다 받음·받을 수 있음·대기 중 하나로 모습을 맞춘다.
        foreach (UI_AttendanceSlot slot in _slots)
        {
            slot.SetState(state.IsClaimed(slot.Day), state.IsReady(slot.Day));
        }

        // 받을 보상이 없으면 수령 버튼을 누르지 못하게 한다.
        if (_claimButton != null)
        {
            _claimButton.interactable = state.HasUnclaimed;
        }

        // 받을 것이 남았는지에 따라 안내 글을 바꾼다.
        SetMessage(state.HasUnclaimed ? "오늘 출석 보상을 받으세요." : "오늘 보상을 받았어요. 내일 또 만나요!");
    }

    private void SetVisible(bool isVisible)
    {
        // 오브젝트는 켜 둔 채 Canvas만 끄고 켠다. 꺼져 있어도 상태 변경을 계속 받기 위해서다.
        if (_canvas != null)
        {
            _canvas.enabled = isVisible;
        }

        // 닫혀 있는 동안에는 뒤쪽 화면이 눌리도록 레이캐스터도 함께 끈다.
        if (_raycaster != null)
        {
            _raycaster.enabled = isVisible;
        }
    }

    private void SetMessage(string message)
    {
        // 안내 글 칸이 있으면 글을 바꾼다.
        if (_messageText != null)
        {
            _messageText.text = message;
        }
    }
}
