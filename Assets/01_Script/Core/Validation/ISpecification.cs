// 어떤 값이 규칙을 지키는지 예·아니오로 답하고, 어겼을 때의 안내문을 아는 명세의 약속.
public interface ISpecification<T>
{
    // 값이 규칙을 지키면 true다.
    bool IsSatisfiedBy(T target);

    // 규칙을 어겼을 때 사람에게 보일 안내문.
    string ErrorMessage { get; }
}
