using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록 창을 그리는 UI 클래스. 매니저가 들고 있는 공지로 줄을 만들고, 줄을 누르면 상세 창을 연다.
public class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _errorText;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    // 지금 목록에 만들어 둔 줄
    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    private void Awake()
    {
        // 버튼 누름을 코드에서 잇는다. 상세 창의 닫기는 목록 창까지 닫는다.
        _closeButton.onClick.AddListener(Close);
        _detailPopup.OnCloseAllRequested += Close;
    }

    private void OnEnable()
    {
        // 1. 창이 켜져 있는 동안 공지가 바뀌면 다시 그리도록 구독한다.
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged += Refresh;
        }

        // 2. 켜질 때 지금 값으로 한 번 그린다.
        Refresh();
    }

    private void OnDisable()
    {
        // 꺼질 때 구독을 푼다. 매니저가 먼저 사라졌을 수 있으니 확인한다.
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged -= Refresh;
        }
    }

    public void Open()
    {
        // 창을 켠다. 켜지는 순간 OnEnable이 지금 공지로 다시 그린다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 상세 창과 목록 창을 함께 끈다.
        _detailPopup.Close();
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 1. 매니저가 없으면 그릴 것이 없다.
        NoticeManager manager = NoticeManager.Instance;
        if (manager == null)
        {
            _errorText.SetActive(true);
            return;
        }

        // 2. 한 번도 읽지 못했고 실패했으면 안내 글을 켠다.
        _errorText.SetActive(manager.HasError && !manager.HasLoaded);

        // 3. 공지 수만큼 줄을 맞춘다. 모자라면 만들고 남으면 끈다.
        IReadOnlyList<Notice> notices = manager.Notices;
        while (_items.Count < notices.Count)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.OnClicked += OnItemClicked;
            _items.Add(item);
        }

        // 4. 줄마다 공지를 그린다.
        for (int i = 0; i < _items.Count; i++)
        {
            bool hasNotice = i < notices.Count;
            _items[i].gameObject.SetActive(hasNotice);
            if (hasNotice)
            {
                _items[i].Set(notices[i]);
            }
        }
    }

    private void OnItemClicked(Notice notice)
    {
        // 누른 공지로 상세 창을 연다.
        _detailPopup.Open(notice);
    }
}
