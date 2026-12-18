using System;
using System.Collections;
using System.Threading.Tasks;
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

    [SerializeField] private GameObject _restartPanel;
    [SerializeField] private TextMeshProUGUI _restartMessageText;
    [SerializeField] private Button _restartButton;

    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    // 게임 씬을 불러오는 중이면 true다.
    private bool _isLoading;

    // 가입·로그인의 답을 기다리는 중이면 true다. 기다리는 동안 버튼을 또 누를 수 없게 한다.
    private bool _isAuthenticating;

    // 진행 데이터를 끝내 받지 못해 다시 시작해야 하면 true다. 이때는 입력을 다시 열어 주지 않는다.
    private bool _isRestartRequired;

    private void Start()
    {
        // 처음에는 안내 글을 비우고 로그인 화면만 보인다. 다시 시작 안내 팝업은 꺼 둔다.
        SetMessage(string.Empty);
        SetPanels(showLoading: false);
        _restartPanel.SetActive(false);

        // 로그인 버튼과 다시 시작 버튼의 클릭을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _restartButton.onClick.AddListener(OnRestartButtonClicked);
    }

    private void OnDestroy()
    {
        // 두 버튼의 클릭 구독을 해제한다.
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _restartButton.onClick.RemoveListener(OnRestartButtonClicked);
    }

    // 버튼이 부르는 메서드라 async void로 둔다.
    private async void OnLoginButtonClicked()
    {
        // 1. 이미 답을 기다리는 중이거나 게임 씬을 불러오는 중이면 다시 하지 않는다.
        if (_isAuthenticating || _isLoading)
        {
            return;
        }

        // 2. 답이 올 때까지 두 입력 칸과 버튼을 모두 잠가 다른 것을 누르지 못하게 한다.
        _isAuthenticating = true;
        SetInputInteractable(false);

        try
        {
            // 3. 두 칸의 글자로 가입 또는 로그인을 맡기고 답을 기다린다.
            AuthResult result = await _logInOrRegisterUseCase.ExecuteAsync(_emailInput.text, _passwordInput.text);

            // 4. 기다리는 사이에 화면이 사라졌으면 더 할 일이 없다.
            if (this == null)
            {
                return;
            }

            // 5. 실패하면 이유를 안내 글에 보인다.
            if (!result.IsSuccess)
            {
                SetMessage(GetFailMessage(result.FailReason));
                return;
            }

            // 6. 성공하면 안내 글과 Console에 남긴다.
            string message = $"로그인 성공! {AccountManager.Instance.Email}";
            SetMessage(message);
            Debug.Log(message);

            // 7. 게임 씬을 열기 전에 진행 데이터를 받는다. GameScene의 두 매니저가 Awake에서 바로 읽기 때문이다.
            if (!await TryLoadPlayerDataAsync())
            {
                return;
            }

            // 8. 진행 데이터를 다 받았으면 게임 씬을 연다.
            StartCoroutine(LoadGameSceneRoutine());
        }
        catch (ArgumentException exception)
        {
            // 9. 이메일이나 비밀번호가 규칙을 어기면 Account가 예외를 던진다. 그 안내문을 그대로 보인다.
            SetMessage(GetRuleMessage(exception));
        }
        finally
        {
            // 10. 게임 씬을 여는 중도, 다시 시작해야 하는 것도 아니면 입력을 다시 열어 준다.
            _isAuthenticating = false;
            if (this != null && !_isLoading && !_isRestartRequired)
            {
                SetInputInteractable(true);
            }
        }
    }

    // 진행 데이터를 받는다. 받았으면 true를, 끝내 받지 못해 안내 팝업을 띄웠으면 false를 돌려준다.
    private async Task<bool> TryLoadPlayerDataAsync()
    {
        // 1. 진행 데이터를 들고 있을 매니저가 씬에 없으면 게임을 시작할 수 없다.
        if (PlayerDataManager.Instance == null)
        {
            Debug.LogWarning("PlayerDataManager가 씬에 없어 진행 데이터를 받을 수 없습니다.");
            ShowRestartPopup("진행 데이터를 불러오지 못했습니다.\n게임을 다시 시작해 주세요.");
            return false;
        }

        // 2. 받는 동안 기다리는 중임을 알린다. 입력과 버튼은 이미 잠겨 있다.
        SetMessage("진행 데이터를 불러오는 중...");

        try
        {
            // 3. 매니저가 정해진 횟수만큼 다시 해 본다.
            await PlayerDataManager.Instance.LoadAsync(AccountManager.Instance.UserId);
        }
        catch (InvalidOperationException exception)
        {
            // 4. 끝까지 실패하면 게임을 다시 시작하라고 안내한다.
            Debug.LogWarning(exception.Message);
            if (this != null)
            {
                ShowRestartPopup("진행 데이터를 불러오지 못했습니다.\n게임을 다시 시작해 주세요.");
            }

            return false;
        }

        // 5. 기다리는 사이에 화면이 사라졌으면 더 할 일이 없다.
        return this != null;
    }

    private void ShowRestartPopup(string message)
    {
        // 다시 시작할 때까지 입력과 버튼을 잠가 둔다.
        _isRestartRequired = true;
        SetInputInteractable(false);

        // 로그인 화면과 로딩 화면을 모두 내려 안내 팝업만 남긴다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(false);

        // 안내 글을 넣고 팝업을 보인다.
        _restartMessageText.text = message;
        _restartPanel.SetActive(true);
    }

    private void OnRestartButtonClicked()
    {
        // 들고 있던 로그인 정보를 비우고 로그인 화면을 처음부터 다시 연다.
        if (AccountManager.Instance != null)
        {
            AccountManager.Instance.LogOut();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetInputInteractable(bool interactable)
    {
        // 기다리는 동안 다른 것을 누르지 못하도록 두 입력 칸과 로그인 버튼을 함께 잠그고 연다.
        _emailInput.interactable = interactable;
        _passwordInput.interactable = interactable;
        _loginButton.interactable = interactable;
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
            case AuthFailReason.EmailNotConfirmed:
                return "가입했습니다. 메일함에서 인증 링크를 누른 뒤\n다시 로그인해 주세요.";
            default:
                return "로그인하지 못했습니다.";
        }
    }
}
