using System.Text.RegularExpressions;

// 이메일이 기획의 규칙(「이름@도메인.끝」 꼴)을 지키는지 예·아니오로 답하는 명세 클래스.
public class EmailSpecification : ISpecification<string>
{
    // 「이름@도메인.끝」 꼴: 공백과 @가 없는 이름, 점으로 이어진 도메인.
    private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$", RegexOptions.Compiled);

    // 규칙을 어겼을 때 사람에게 보일 안내문.
    public string ErrorMessage => "이메일은 「이름@도메인.끝」 꼴이어야 합니다.";

    public bool IsSatisfiedBy(string email)
    {
        // 비어 있으면 규칙을 지킬 수 없다.
        if (email == null)
        {
            return false;
        }

        // 앞뒤 공백을 지우고 소문자로 맞춘다. Account 생성자와 같은 순서다.
        string normalizedEmail = email.Trim().ToLowerInvariant();

        // 다듬은 글자가 「이름@도메인.끝」 꼴인지 답한다.
        return EmailPattern.IsMatch(normalizedEmail);
    }
}
