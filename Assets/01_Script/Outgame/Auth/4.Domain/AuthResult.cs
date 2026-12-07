// 가입이나 로그인이 성공했는지와, 실패했다면 그 이유를 담는 결과.
public class AuthResult
{
    public bool IsSuccess { get; }

    // 성공이면 null이다.
    public AuthFailReason? FailReason { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
    }
}
