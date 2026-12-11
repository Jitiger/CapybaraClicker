using NUnit.Framework;

// 비밀번호 명세가 규칙대로 답하는지 확인하는 테스트.
public class PasswordSpecificationTests
{
    [Test]
    public void 영문과_숫자가_있는_8자는_통과한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 8자 비밀번호를 묻는다.
        bool result = spec.IsSatisfiedBy("capy1234");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 일곱_자면_막힌다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 영문과 숫자가 있지만 한 자 모자란 7자를 묻는다.
        bool result = spec.IsSatisfiedBy("capy123");

        // 확인: 최소 길이에 못 미치므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 서른_자면_통과한다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 영문 29자에 숫자 하나를 붙인 30자를 묻는다.
        bool result = spec.IsSatisfiedBy(new string('a', 29) + "1");

        // 확인: 최대 길이와 같으므로 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 서른한_자면_막힌다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 영문 30자에 숫자 하나를 붙인 31자를 묻는다.
        bool result = spec.IsSatisfiedBy(new string('a', 30) + "1");

        // 확인: 최대 길이를 넘으므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 영문만_있으면_막힌다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 길이는 넉넉하지만 숫자가 없는 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("capybara");

        // 확인: 숫자가 없으므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 숫자만_있으면_막힌다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 길이는 넉넉하지만 영문이 없는 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("12345678");

        // 확인: 영문이 없으므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void null이면_막힌다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 비밀번호 대신 null을 묻는다.
        bool result = spec.IsSatisfiedBy(null);

        // 확인: 예외 대신 false로 답해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 빈_글자면_막힌다()
    {
        // 준비: 명세를 만든다.
        PasswordSpecification spec = new PasswordSpecification();

        // 실행: 빈 글자를 묻는다.
        bool result = spec.IsSatisfiedBy(string.Empty);

        // 확인: 최소 길이에 못 미치므로 막혀야 한다.
        Assert.That(result, Is.False);
    }
}
