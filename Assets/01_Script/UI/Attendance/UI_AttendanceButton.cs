using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 그리는 UI 클래스. 창을 열고, 받을 보상이 있으면 RedDot을 켠다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 출석 창을 연다.
        if (_button != null)
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        // 상태가 바뀔 때마다 RedDot을 다시 맞추도록 구독한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
        }

        // 시작할 때 지금 값으로 한 번 맞춘다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 사라질 때 구독을 푼다. 매니저가 먼저 사라졌을 수 있으니 확인한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    private void OnButtonClicked()
    {
        // 창을 연다.
        if (_popup != null)
        {
            _popup.Open();
        }
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 바뀐 상태를 매니저가 다시 계산해 주므로 다시 그리기만 한다.
        Refresh();
    }

    private void Refresh()
    {
        // 오늘 받을 수 있을 때만 RedDot을 켠다.
        if (_redDot != null)
        {
            _redDot.SetActive(AttendanceManager.Instance != null && AttendanceManager.Instance.CanClaim);
        }
    }
}
