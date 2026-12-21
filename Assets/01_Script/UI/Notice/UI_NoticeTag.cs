using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류에 맞춰 태그 그림과 글(공지·이벤트·업데이트)을 바꾸는 UI 클래스. 목록 항목과 상세 창이 함께 쓴다.
public class UI_NoticeTag : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _label;

    [Header("종류별 태그 그림")]
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public void Set(NoticeType type)
    {
        // 1. 종류에 맞는 그림을 고른다.
        _image.sprite = type switch
        {
            NoticeType.Event => _eventSprite,
            NoticeType.Update => _updateSprite,
            _ => _noticeSprite,
        };

        // 2. 종류에 맞는 글을 적는다.
        _label.text = type switch
        {
            NoticeType.Event => "이벤트",
            NoticeType.Update => "업데이트",
            _ => "공지",
        };
    }
}
