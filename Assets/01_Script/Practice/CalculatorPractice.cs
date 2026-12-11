using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 두 수를 입력받아 서버의 사칙연산 API를 부르고 결과를 화면에 보여 주는 연습 스크립트
public class CalculatorPractice : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private TMP_Text _resultText;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;

    private void Start()
    {
        // 버튼마다 서버의 어느 경로를 부를지 이어 준다
        _addButton.onClick.AddListener(() => Calculate("add"));
        _subButton.onClick.AddListener(() => Calculate("sub"));
        _mulButton.onClick.AddListener(() => Calculate("mul"));
        _divButton.onClick.AddListener(() => Calculate("div"));

        _resultText.text = "두 수를 넣고 버튼을 누르세요";
    }

    private void OnDestroy()
    {
        // 씬을 떠날 때 연결을 끊는다
        _addButton.onClick.RemoveAllListeners();
        _subButton.onClick.RemoveAllListeners();
        _mulButton.onClick.RemoveAllListeners();
        _divButton.onClick.RemoveAllListeners();
    }

    private void Calculate(string operation)
    {
        // 두 칸이 정수인지 먼저 본다. 아니면 서버를 부르지 않는다
        if (!int.TryParse(_number1Input.text, out int number1)
            || !int.TryParse(_number2Input.text, out int number2))
        {
            _resultText.text = "두 칸에 정수를 넣어 주세요";
            return;
        }

        StartCoroutine(GetResult(operation, number1, number2));
    }

    private IEnumerator GetResult(string operation, int number1, int number2)
    {
        // 경로 뒤에 ?이름=값&이름=값으로 두 수를 붙인다
        string url = $"{_baseUrl}/{operation}?number1={number1}&number2={number2}";

        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        // 실패했으면 까닭을 화면과 Console에 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            _resultText.text = GetFailureMessage(request);
            Debug.LogError($"계산하지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON에서 result 값만 꺼내 보여 준다
        CalculateResponse response = Parse<CalculateResponse>(request.downloadHandler.text);
        _resultText.text = response == null ? "결과를 읽지 못했습니다" : $"= {response.result}";
    }

    private string GetFailureMessage(UnityWebRequest request)
    {
        // 서버에 닿지 못한 실패는 돌려받은 본문이 없다
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            return "서버에 닿지 못했습니다. 서버가 켜져 있는지 보세요";
        }

        // 서버가 거절한 실패는 {"detail": "..."}로 까닭을 보낸다
        ErrorResponse error = Parse<ErrorResponse>(request.downloadHandler.text);
        if (error == null || string.IsNullOrEmpty(error.detail))
        {
            return $"실패했습니다: {request.responseCode}";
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
