using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 그려진 키패드를 눌러 두 수와 연산을 고르고, 서버에 계산을 맡겨 화면에 보여 주는 계산기
public class UI_Calculate : MonoBehaviour
{
    // 버튼 넷이 부를 연산. 이름을 소문자로 바꿔 주소의 경로로 쓴다
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    private const int MaxDigits = 9;

    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";

    [SerializeField] private TextMeshProUGUI _displayText;
    [SerializeField] private Button[] _digitButtons = new Button[10];
    [SerializeField] private Button _clearButton;
    [SerializeField] private Button _equalsButton;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;

    // 먼저 누른 수와 나중에 누른 수. 아직 안 누른 칸은 빈 글자다
    private string _number1 = string.Empty;
    private string _number2 = string.Empty;
    private OperationType _operation;
    private bool _hasOperation;
    private bool _isEnteringSecond;
    private bool _isShowingResult;
    private bool _isWaiting;

    private void Start()
    {
        // 숫자 키 열 개를 제 숫자에 이어 준다
        for (int digit = 0; digit < _digitButtons.Length; digit++)
        {
            int captured = digit;
            _digitButtons[digit].onClick.AddListener(() => OnDigitButtonClick(captured));
        }

        // 연산 키 넷을 제 연산에 이어 준다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));

        _clearButton.onClick.AddListener(OnClearButtonClick);
        _equalsButton.onClick.AddListener(OnEqualsButtonClick);

        OnClearButtonClick();
    }

    private void OnDestroy()
    {
        // 씬을 떠날 때 연결을 끊는다
        foreach (Button digitButton in _digitButtons)
        {
            digitButton.onClick.RemoveAllListeners();
        }

        _addButton.onClick.RemoveAllListeners();
        _subButton.onClick.RemoveAllListeners();
        _mulButton.onClick.RemoveAllListeners();
        _divButton.onClick.RemoveAllListeners();
        _clearButton.onClick.RemoveAllListeners();
        _equalsButton.onClick.RemoveAllListeners();
    }

    private void OnDigitButtonClick(int digit)
    {
        if (_isWaiting)
        {
            return;
        }

        // 결과를 보여 주던 중에 숫자를 누르면 새 계산을 시작한다
        if (_isShowingResult)
        {
            OnClearButtonClick();
        }

        string current = _isEnteringSecond ? _number2 : _number1;

        // 0 하나만 있는 칸에 숫자를 누르면 0을 밀어내고, 칸이 다 차면 더 받지 않는다
        if (current == "0")
        {
            current = string.Empty;
        }

        if (current.Length >= MaxDigits)
        {
            return;
        }

        current += digit.ToString();

        if (_isEnteringSecond)
        {
            _number2 = current;
        }
        else
        {
            _number1 = current;
        }

        _displayText.text = current;
    }

    private void OnOperationButtonClick(OperationType operation)
    {
        if (_isWaiting)
        {
            return;
        }

        // 결과가 떠 있으면 그 결과를 첫 수로 삼아 이어서 계산한다
        if (_isShowingResult)
        {
            _number2 = string.Empty;
            _isShowingResult = false;
        }

        // 첫 수를 누르기도 전에 연산을 고르면 아무 일도 하지 않는다
        if (string.IsNullOrEmpty(_number1))
        {
            return;
        }

        _operation = operation;
        _hasOperation = true;
        _isEnteringSecond = true;
        _number2 = string.Empty;
        _displayText.text = GetOperationSymbol(operation);
    }

    private void OnEqualsButtonClick()
    {
        if (_isWaiting)
        {
            return;
        }

        // 두 수와 연산이 다 있어야 서버에 보낸다
        if (!_hasOperation || string.IsNullOrEmpty(_number1) || string.IsNullOrEmpty(_number2))
        {
            return;
        }

        StartCoroutine(GetCalculate(int.Parse(_number1), int.Parse(_number2), _operation));
    }

    private void OnClearButtonClick()
    {
        // 누른 것을 모두 지우고 처음으로 돌아간다
        _number1 = string.Empty;
        _number2 = string.Empty;
        _hasOperation = false;
        _isEnteringSecond = false;
        _isShowingResult = false;
        _displayText.text = "0";
    }

    private IEnumerator GetCalculate(int number1, int number2, OperationType type)
    {
        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 답을 기다리는 동안에는 키를 받지 않는다
        _isWaiting = true;
        _displayText.text = "...";

        // 주소로 보낼 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(finalUrl);
        yield return request.SendWebRequest();

        _isWaiting = false;
        _isShowingResult = true;
        _isEnteringSecond = false;

        // 실패했으면 까닭을 화면과 Console에 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            _displayText.text = GetFailureMessage(request);
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON에서 result 값만 꺼내 보여 준다
        CalculateResponse response = Parse<CalculateResponse>(request.downloadHandler.text);
        if (response == null)
        {
            _displayText.text = "읽지 못했어요";
            yield break;
        }

        _displayText.text = response.result.ToString();
        _number1 = response.result.ToString();
    }

    private string GetOperationSymbol(OperationType operation)
    {
        // 연산을 고른 것이 보이도록 화면에 기호를 띄운다
        switch (operation)
        {
            case OperationType.Add: return "+";
            case OperationType.Sub: return "-";
            case OperationType.Mul: return "×";
            case OperationType.Div: return "÷";
            default: return "?";
        }
    }

    private string GetFailureMessage(UnityWebRequest request)
    {
        // 서버에 닿지 못한 실패는 돌려받은 본문이 없다
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            return "서버가 꺼져 있어요";
        }

        // 서버가 거절한 실패는 {"detail": "..."}로 까닭을 보낸다
        ErrorResponse error = Parse<ErrorResponse>(request.downloadHandler.text);
        if (error == null || string.IsNullOrEmpty(error.detail))
        {
            return $"실패 {request.responseCode}";
        }

        return error.detail;
    }

    private T Parse<T>(string json) where T : class
    {
        // 서버가 늘 제 모양으로 답한다고 믿지 않는다
        try
        {
            return JsonUtility.FromJson<T>(json);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    // 서버가 성공했을 때 돌려주는 {"result": 3} 모양
    [Serializable]
    private class CalculateResponse
    {
        public float result;
    }

    // 서버가 거절했을 때 돌려주는 {"detail": "..."} 모양
    [Serializable]
    private class ErrorResponse
    {
        public string detail;
    }
}
