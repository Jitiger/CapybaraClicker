using System;

// 서버가 가입·로그인에 성공했을 때 돌려주는 JSON의 모양.
// JsonUtility는 필드 이름을 그대로 JSON의 키로 쓰므로 서버의 키와 똑같이 public 필드로 둔다.
[Serializable]
public class LoginResponse
{
    public string email;
    public string access_token;
}
