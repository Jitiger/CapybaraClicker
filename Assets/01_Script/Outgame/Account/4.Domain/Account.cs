using System;

// 가입이나 로그인에 쓰는 이메일과 비밀번호를 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 객체.
public sealed class Account
{
    // 이메일과 비밀번호가 지켜야 할 규칙. 규칙 자체는 명세 클래스에만 있다.
    private static readonly ISpecification<string> EmailRule = new EmailSpecification();
    private static readonly ISpecification<string> PasswordRule = new PasswordSpecification();

    public string Email { get; }

    public string Password { get; }

    public Account(string email, string password)
    {
        // 이메일이 비어 있으면 만들 수 없다.
        if (email == null)
        {
            throw new ArgumentNullException(nameof(email), "이메일이 비어 있습니다.");
        }

        // 앞뒤 공백을 지우고 소문자로 맞춘다.
        string normalizedEmail = email.Trim().ToLowerInvariant();

        // 이메일 규칙을 어기면 명세의 안내문으로 막는다.
        if (!EmailRule.IsSatisfiedBy(normalizedEmail))
        {
            throw new ArgumentException(EmailRule.ErrorMessage, nameof(email));
        }

        // 비밀번호 규칙을 어기면 명세의 안내문으로 막는다.
        if (!PasswordRule.IsSatisfiedBy(password))
        {
            throw new ArgumentException(PasswordRule.ErrorMessage, nameof(password));
        }

        Email = normalizedEmail;
        Password = password;
    }
}
