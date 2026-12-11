using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면의 입력을 받아 가입·로그인을 맡기고, 성공하면 로딩 화면과 함께 게임 씬을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    // 게임 씬을 불러오는 중이면 true다.
    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비우고 로그인 화면만 보인다.
        SetMessage(string.Empty);
        SetPanels(showLoading: false);

        // 로그인 버튼 클릭을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 클릭 구독을 해제한다.
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 이미 게임 씬을 불러오는 중이면 다시 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸의 글자로 가입 또는 로그인을 맡긴다.
        // 이메일이나 비밀번호가 규칙을 어기면 Account가 예외를 던지므로, 그 안내문을 그대로 보인다.
        AuthResult result;
        try
        {
            result = _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);
        }
        catch (ArgumentException exception)
        {
            SetMessage(GetRuleMessage(exception));
            return;
        }

        // 실패하면 이유를 안내 글에 보인다.
        if (!result.IsSuccess)
        {
            SetMessage(GetFailMessage(result.FailReason));
            return;
        }

        // 성공하면 안내 글과 Console에 남기고 게임 씬을 연다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        SetMessage(message);
        Debug.Log(message);
        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 두 번 불러오지 않게 표시하고 로딩 화면으로 바꾼다.
        _isLoading = true;
        SetPanels(showLoading: true);
        SetProgress(0f);

        // 게임 씬을 비동기로 불러온다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 불러오는 동안 진행률을 보인다. progress는 0.9에서 멈췄다가 씬이 바뀐다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / 0.9f));
            yield return null;
        }
    }

    private void SetPanels(bool showLoading)
    {
        // 로그인 화면과 로딩 화면 중 하나만 켠다.
        _loginPanel.SetActive(!showLoading);
        _loadingPanel.SetActive(showLoading);
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자를 함께 맞춘다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
    }

    private void SetMessage(string message)
    {
        // 안내 글을 바꾼다.
        _messageText.text = message;
    }

    private static string GetRuleMessage(ArgumentException exception)
    {
        // ArgumentException은 안내문 뒤에 어느 매개변수인지를 덧붙인다. 사람에게는 앞 줄만 보인다.
        string message = exception.Message.Split('\n')[0];

        // 덧붙임이 같은 줄에 오는 환경도 있으므로 그때도 잘라 낸다.
        int parameterIndex = message.IndexOf(" (Parameter", StringComparison.Ordinal);
        if (parameterIndex >= 0)
        {
            message = message.Substring(0, parameterIndex);
        }

        return message.Trim();
    }

    private static string GetFailMessage(AuthFailReason? reason)
    {
        // 실패 이유마다 한국어 안내 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인하지 못했습니다.";
        }
    }
}
