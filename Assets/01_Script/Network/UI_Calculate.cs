using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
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

    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";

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

        // 2. 서버가 돌려준 답을 기다렸다가 받는다
        string result = await GetCalculate(number1, number2, type);

        // 3. 받은 답을 화면에 적는다
        _resultText.text = result;
    }

    // 서버에 두 수와 연산을 보내고 돌려받은 글자를 그대로 준다
    private async Task<string> GetCalculate(int number1, int number2, OperationType type)
    {
        // 1. 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 2. 주소로 보낼 요청 객체를 만든다
        using UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 3. 요청을 보내고 응답을 기다린다. 기다리는 동안 화면은 멈추지 않는다
        await request.SendWebRequest();

        // 4. 요청이 실패했다면 까닭을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            return request.downloadHandler.text;
        }

        // 5. 성공이면 응답 코드와 받은 글자를 남기고 돌려준다
        Debug.Log(request.responseCode);
        Debug.Log(request.downloadHandler.text);

        return request.downloadHandler.text;
    }
}
