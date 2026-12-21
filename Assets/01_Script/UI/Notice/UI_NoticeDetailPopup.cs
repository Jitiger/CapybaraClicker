using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 한 건의 태그, 제목, 내용을 보여 주는 상세 창 UI 클래스.
public class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _subjectText;
    [SerializeField] private TextMeshProUGUI _bodyText;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;

    // 닫기 버튼을 눌러 목록 창까지 닫아야 할 때 호출되는 이벤트
    public event Action OnCloseAllRequested;

    private void Awake()
    {
        // 「목록으로」는 이 창만 닫고, 닫기는 목록 창까지 닫게 알린다.
        _listButton.onClick.AddListener(Close);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    public void Open(Notice notice)
    {
        // 1. 종류에 맞는 태그와 제목, 내용을 그린다.
        _tag.Set(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;

        // 2. 창을 켜고 내용을 맨 위부터 보이게 한다.
        gameObject.SetActive(true);
        _bodyScroll.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void OnCloseButtonClicked()
    {
        // 목록 창까지 닫아 달라고 알린다.
        OnCloseAllRequested?.Invoke();
    }
}
