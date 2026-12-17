using System;
using System.Threading.Tasks;
using UnityEngine;

// 가입과 로그인을 이 기기가 아니라 게임 서버에 물어보는 인증 서비스. IAuthService의 서버 구현이다.
public class ServerAuthService : IAuthService
{
    // 서버가 열어 둔 가입과 로그인의 주소.
    private const string RegisterPath = "/auth/register";
    private const string LogInPath = "/auth/login";

    // 서버가 「이미 가입한 이메일」에 돌려주는 상태 코드.
    private const long BadRequest = 400;

    // 서버가 「이메일이나 비밀번호가 틀렸다」에 돌려주는 상태 코드.
    private const long Unauthorized = 401;

    public async Task<AuthResult> RegisterAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이메일과 비밀번호를 서버가 읽는 JSON 본문으로 만든다.
        string json = ToJson(account);

        // 서버에 가입을 맡기고 답이 올 때까지 기다린다.
        ServerResponse response = await ServerApi.PostAsync(RegisterPath, json);

        // 200번대면 가입에 성공한 것이다. 서버가 함께 보낸 이메일과 토큰을 꺼내 담는다.
        if (response.IsSuccess)
        {
            LoginResponse body = JsonUtility.FromJson<LoginResponse>(response.Body);
            return new AuthResult(true, null, body.email, body.access_token);
        }

        // 서버는 이미 가입한 이메일에 400을 돌려준다.
        if (response.StatusCode == BadRequest)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        // 그 밖의 답은 이유를 알 수 없는 실패로 본다. 서버에 닿지 못했으면 상태 코드가 0이다.
        Debug.LogWarning($"서버가 가입을 처리하지 못했습니다: {response.StatusCode} {response.Body}");
        return new AuthResult(false, null);
    }

    public async Task<AuthResult> LogInAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이메일과 비밀번호를 서버가 읽는 JSON 본문으로 만든다.
        string json = ToJson(account);

        // 서버에 로그인을 맡기고 답이 올 때까지 기다린다.
        ServerResponse response = await ServerApi.PostAsync(LogInPath, json);

        // 200번대면 로그인에 성공한 것이다. 서버가 함께 보낸 이메일과 토큰을 꺼내 담는다.
        if (response.IsSuccess)
        {
            LoginResponse body = JsonUtility.FromJson<LoginResponse>(response.Body);
            return new AuthResult(true, null, body.email, body.access_token);
        }

        // 서버는 없는 이메일과 틀린 비밀번호를 가리지 않고 401로 답한다.
        // 이 메서드는 가입이 400으로 막힌 뒤에 불리므로 이메일은 있는 것으로 보고 비밀번호가 틀렸다고 알린다.
        if (response.StatusCode == Unauthorized)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        // 그 밖의 답은 이유를 알 수 없는 실패로 본다. 서버에 닿지 못했으면 상태 코드가 0이다.
        Debug.LogWarning($"서버가 로그인을 처리하지 못했습니다: {response.StatusCode} {response.Body}");
        return new AuthResult(false, null);
    }

    public void LogOut()
    {
        // 서버에 로그인 상태를 따로 남기지 않으므로 알릴 것이 없다.
    }

    // 계정을 서버가 읽는 JSON 본문으로 바꾸는 유일한 곳.
    private static string ToJson(Account account)
    {
        return JsonUtility.ToJson(new RequestBody(account.Email, account.Password));
    }

    // 서버의 AccountRequest와 같은 모양. JsonUtility는 필드 이름을 그대로 JSON의 키로 쓰므로 public 필드로 둔다.
    [Serializable]
    public class RequestBody
    {
        public string email;
        public string password;

        public RequestBody(string email, string password)
        {
            this.email = email;
            this.password = password;
        }
    }
}
