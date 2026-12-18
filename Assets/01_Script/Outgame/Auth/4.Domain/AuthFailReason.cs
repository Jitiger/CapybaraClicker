// 가입이나 로그인이 실패한 이유.
public enum AuthFailReason
{
    // 이미 가입된 이메일이다.
    EmailAlreadyExists,

    // 가입되지 않은 계정이다.
    AccountNotFound,

    // 비밀번호가 맞지 않는다.
    WrongPassword,

    // 가입은 되었지만 메일로 온 링크를 아직 누르지 않아 로그인할 수 없다.
    EmailNotConfirmed,
}
