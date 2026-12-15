using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 칸 두 개에 적은 수를 서버에 보내 사칙연산을 맡기고, 받은 답을 글자로 보여 주는 계산기
public class UI_Calculate : MonoBehaviour
{
    // 버튼 넷이 고르는 연산. 이름을 소문자로 바꿔 주소의 경로로 쓴다
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        // 버튼 넷을 저마다의 연산에 이어 준다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    // 버튼이 부르는 메서드라 async void로 둔다
    private async void OnOperationButtonClick(OperationType type)
    {
        // 1. 칸에 적힌 글자를 수로 바꾼다
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        // 2. 계산 결과(JSON 글자)를 서버에서 받아 온다
        string result = await GetCalculateAsync(number1, number2, type);

        // 3. 받지 못했으면 실패했다고 보여 주고 끝낸다
        if (result == null)
        {
            _resultText.text = "계산하지 못했습니다";
            return;
        }

        // 4. JSON 글자를 CalculateResult 객체로 바꾼다
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);

        // 5. 객체의 필드로 값을 꺼내 화면에 넣는다
        _resultText.text = calculateResult.result.ToString();
    }

    // 서버에 두 수와 연산을 보내고 돌려받은 글자를 준다. 실패하면 null이다
    private async UniTask<string> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // 1. 두 수를 쿼리 매개변수로 담는다
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "number1", number1.ToString() },
            { "number2", number2.ToString() }
        };

        // 2. Add → add처럼 연산 이름을 경로로 쓴다
        string path = $"/calculate/{type.ToString().ToLowerInvariant()}";

        // 3. 서버의 답을 기다렸다가 성공했을 때만 본문을 돌려준다
        ServerResponse response = await ServerApi.GetAsync(path, parameters);
        return response.IsSuccess ? response.Body : null;
    }
}
