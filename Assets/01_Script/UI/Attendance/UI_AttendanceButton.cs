using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 눌러 팝업을 열고, 받지 않은 보상이 있으면 빨간 점을 켜는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        // 버튼 클릭을 구독한다.
        if (_button != null)
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        // 출석 상태가 바뀔 때 빨간 점을 다시 맞추도록 구독한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

        // 지금 상태로 한 번 맞춘다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 출석 상태 변경 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
    }

    private void OnButtonClicked()
    {
        // 팝업을 연다.
        if (_popup != null)
        {
            _popup.Open();
        }
    }

    private void OnAttendanceChanged(IReadOnlyAttendance state)
    {
        // 상태가 바뀌었으니 빨간 점을 다시 맞춘다.
        Refresh();
    }

    private void Refresh()
    {
        // 받지 않은 보상이 있을 때만 빨간 점을 켠다.
        if (_redDot != null)
        {
            _redDot.SetActive(AttendanceManager.Instance.State.HasUnclaimed);
        }
    }
}
