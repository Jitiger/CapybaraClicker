using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄을 그리는 UI 클래스. 누르면 이 공지를 알린다.
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    // 이 줄이 보여 주는 공지
    private Notice _notice;

    // 이 줄을 눌렀을 때 공지와 함께 호출되는 이벤트. 공지 창이 상세 창을 연다.
    public event Action<Notice> OnClicked;

    private void Awake()
    {
        // 버튼 누름을 코드에서 잇는다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    public void Set(Notice notice)
    {
        // 1. 누를 때 넘길 공지를 들고 있는다.
        _notice = notice;

        // 2. 종류에 맞는 태그와 제목, 내용을 그린다.
        _tag.Set(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;
    }

    private void OnButtonClicked()
    {
        // 들고 있는 공지를 알린다.
        OnClicked?.Invoke(_notice);
    }
}
