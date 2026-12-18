// 가입이나 로그인이 성공했는지와, 실패했다면 그 이유를 담는 결과.
public class AuthResult
{
    public bool IsSuccess { get; }

    // 성공이면 null이다.
    public AuthFailReason? FailReason { get; }

    // 로그인한 계정의 이메일. 실패하면 null이다.
    public string Email { get; }

    // 로그인한 계정을 서버가 가리키는 식별자. 진행 데이터가 누구 것인지 가릴 때 쓴다. 실패하면 null이다.
    public string UserId { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason, string email = null, string userId = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        Email = email;
        UserId = userId;
    }
}
