using UnityEngine;

// 이메일과 비밀번호를 JSON 본문에 담아 POST로 보내는 연습 스크립트
public class AccountRequestTest : MonoBehaviour
{
    [SerializeField] private string _path = "/auth/register";
    [SerializeField] private string _email = "frog@example.com";
    [SerializeField] private string _password = "Frog1234!";

    private async void Start()
    {
        // 1. 객체를 JSON 글자로 바꿔 본문에 담아 보낸다
        string json = JsonUtility.ToJson(new AccountRequest(_email, _password));
        ServerResponse response = await ServerApi.PostAsync(_path, json);

        // 2. 로그인할 때는 본문에 계정이 들어 있으므로 성공 여부만 확인한다
        if (_path == "/auth/login")
        {
            Debug.Log($"로그인 응답: {response.StatusCode}");
            return;
        }

        // 3. 가입은 상태 코드와 본문을 함께 찍는다
        Debug.Log($"{response.StatusCode}: {response.Body}");
    }
}
