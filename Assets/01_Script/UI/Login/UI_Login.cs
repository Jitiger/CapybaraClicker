using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면의 이메일·비밀번호 입력 칸, 안내 글, 로그인 버튼을 들고 있는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        if (_messageText != null)
        {
            _messageText.text = string.Empty;
        }

        // 로그인 버튼 클릭을 구독한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.AddListener(OnLoginButtonClicked);
        }
    }

    private void OnDestroy()
    {
        // 로그인 버튼 클릭 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void OnLoginButtonClicked()
    {
        // 로그인 버튼이 할 일은 다음 장에서 인증 서비스와 잇는다.
    }
}
