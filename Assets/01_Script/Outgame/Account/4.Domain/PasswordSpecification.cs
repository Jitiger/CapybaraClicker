// 비밀번호가 기획의 규칙(8~30자, 영문과 숫자를 함께)을 지키는지 예·아니오로 답하는 명세 클래스.
public class PasswordSpecification : ISpecification<string>
{
    public const int MinLength = 8;
    public const int MaxLength = 30;

    // 규칙을 어겼을 때 사람에게 보일 안내문.
    public string ErrorMessage => $"비밀번호는 {MinLength}~{MaxLength}자여야 하고 영문과 숫자를 하나 이상씩 담아야 합니다.";

    public bool IsSatisfiedBy(string password)
    {
        // 비어 있으면 규칙을 지킬 수 없다.
        if (password == null)
        {
            return false;
        }

        // 길이가 8~30자인지 본다.
        if (password.Length < MinLength || password.Length > MaxLength)
        {
            return false;
        }

        // 영문과 숫자가 하나 이상씩 있는지 센다.
        bool hasLetter = false;
        bool hasDigit = false;
        foreach (char c in password)
        {
            if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z')
            {
                hasLetter = true;
            }
            else if (c >= '0' && c <= '9')
            {
                hasDigit = true;
            }
        }

        // 영문과 숫자가 모두 있어야 통과한다.
        return hasLetter && hasDigit;
    }
}
