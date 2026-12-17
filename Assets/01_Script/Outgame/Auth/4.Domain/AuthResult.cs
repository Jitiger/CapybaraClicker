// 가입이나 로그인이 성공했는지와, 실패했다면 그 이유를 담는 결과.
public class AuthResult
{
    public bool IsSuccess { get; }

    // 성공이면 null이다.
    public AuthFailReason? FailReason { get; }

    // 로그인한 계정의 이메일. 실패하면 null이다.
    public string Email { get; }

    // 서버가 로그인에 성공했을 때 발급한 열쇠. 뒤이은 요청의 Authorization 헤더에 넣는다. 실패하면 null이다.
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason, string email = null, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        Email = email;
        AccessToken = accessToken;
    }
}
