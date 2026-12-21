using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼. 누르면 공지 창을 연다.
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 공지 창을 연다.
        _button.onClick.AddListener(_popup.Open);
    }
}
