using NUnit.Framework;

// 이메일 명세가 규칙대로 답하는지 확인하는 테스트.
public class EmailSpecificationTests
{
    [Test]
    public void 맞는_꼴이면_통과한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 「이름@도메인.끝」 꼴을 묻는다.
        bool result = spec.IsSatisfiedBy("test@capy.com");

        // 확인: 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 앞뒤_공백과_대문자가_섞여_있어도_통과한다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 앞뒤에 공백이 있고 대문자가 섞인 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("  Capy@Test.COM  ");

        // 확인: 명세가 먼저 다듬으므로 통과해야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 골뱅이가_없으면_막힌다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: @가 빠진 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("capy.com");

        // 확인: 이름과 도메인을 가를 수 없으므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 도메인에_점이_없으면_막힌다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 도메인에 점이 없는 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("capy@test");

        // 확인: 「도메인.끝」 꼴이 아니므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 가운데_공백이_있으면_막힌다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 이름 가운데에 공백이 든 글자를 묻는다.
        bool result = spec.IsSatisfiedBy("ca py@test.com");

        // 확인: 앞뒤 공백과 달리 가운데 공백은 다듬어지지 않으므로 막혀야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void null이면_막힌다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 이메일 대신 null을 묻는다.
        bool result = spec.IsSatisfiedBy(null);

        // 확인: 예외 대신 false로 답해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 빈_글자면_막힌다()
    {
        // 준비: 명세를 만든다.
        EmailSpecification spec = new EmailSpecification();

        // 실행: 빈 글자를 묻는다.
        bool result = spec.IsSatisfiedBy(string.Empty);

        // 확인: 이름도 도메인도 없으므로 막혀야 한다.
        Assert.That(result, Is.False);
    }
}
