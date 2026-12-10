using System;
using NUnit.Framework;

// 룰렛 엔티티의 횟수 규칙(오늘 쓴 횟수, 남은 횟수, 돌리기, 날짜 경계)을 확인하는 테스트.
public class RouletteTests
{
    // 하루 무료 횟수의 기획 값.
    private const int DailySpinCount = 3;

    private static readonly DateTime Today = new DateTime(2026, 12, 9);
    private static readonly DateTime Yesterday = new DateTime(2026, 12, 8);

    [Test]
    public void 한_번도_돌리지_않았으면_남은_횟수가_하루_횟수이고_돌릴_수_있다()
    {
        // 준비: 저장된 것이 없는 처음 상태를 만든다.
        Roulette roulette = new Roulette();

        // 실행과 확인: 오늘 기준으로 세 번 남아 있고 돌릴 수 있어야 한다.
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today, DailySpinCount), Is.True);
    }

    [Test]
    public void 어제_모두_쓴_상태라도_오늘은_횟수가_돌아온다()
    {
        // 준비: 어제 세 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, Yesterday);

        // 실행과 확인: 오늘 쓴 횟수는 0이고 남은 횟수는 하루 횟수 그대로여야 한다.
        Assert.That(roulette.GetUsedCount(Today), Is.EqualTo(0));
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(3));
    }

    [Test]
    public void 오늘_두_번_썼으면_한_번_남고_아직_돌릴_수_있다()
    {
        // 준비: 오늘 두 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(2, Today);

        // 실행과 확인: 한 번이 남아 있어야 한다.
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(1));
        Assert.That(roulette.CanSpin(Today, DailySpinCount), Is.True);
    }

    [Test]
    public void 오늘_세_번_모두_썼으면_남은_횟수가_0이고_돌릴_수_없다()
    {
        // 준비: 오늘 세 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, Today);

        // 실행과 확인: 남은 횟수가 없고 돌릴 수 없어야 한다.
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today, DailySpinCount), Is.False);
    }

    [Test]
    public void 하루_횟수를_줄인_뒤_저장값이_더_커도_남은_횟수는_0이다()
    {
        // 준비: 하루 횟수가 5이던 때 다섯 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(5, Today);

        // 실행과 확인: 하루 횟수를 3으로 줄여도 남은 횟수는 음수가 되지 않는다.
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today, DailySpinCount), Is.False);
    }

    [Test]
    public void 자정을_넘기면_오늘_쓴_횟수가_0으로_돌아간다()
    {
        // 준비: 오늘 세 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, Today);

        // 실행과 확인: 23시 59분 59초는 같은 날이고, 다음 날 0시는 새 하루다.
        Assert.That(roulette.GetUsedCount(new DateTime(2026, 12, 9, 23, 59, 59)), Is.EqualTo(3));
        Assert.That(roulette.GetUsedCount(new DateTime(2026, 12, 10, 0, 0, 0)), Is.EqualTo(0));
    }

    [Test]
    public void 돌린_횟수가_음수면_만들_수_없다()
    {
        // 실행과 확인: -1회는 있을 수 없는 값이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(-1, Today));
    }

    [Test]
    public void 한_번_이상_돌렸는데_날짜가_없으면_만들_수_없다()
    {
        // 실행과 확인: 돌린 횟수만 있고 날짜가 없는 상태는 어긋난 값이다.
        Assert.Throws<ArgumentException>(() => new Roulette(1, null));
    }

    [Test]
    public void 돌린_적이_없는데_날짜가_있으면_만들_수_없다()
    {
        // 실행과 확인: 0회인데 날짜가 있는 상태도 어긋난 값이다.
        Assert.Throws<ArgumentException>(() => new Roulette(0, Today));
    }

    [Test]
    public void 처음_상태에서_돌리면_한_번_쓴_것으로_적힌다()
    {
        // 준비: 처음 상태를 만든다.
        Roulette roulette = new Roulette();

        // 실행: 오늘 한 번 돌린다.
        bool spun = roulette.TrySpin(Today, DailySpinCount);

        // 확인: 돌아갔고 횟수와 날짜가 적히고 두 번이 남아야 한다.
        Assert.That(spun, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(2));
    }

    [Test]
    public void 마지막_한_번을_돌리면_남은_횟수가_0이_된다()
    {
        // 준비: 오늘 두 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(2, Today);

        // 실행: 남은 한 번을 돌린다.
        bool spun = roulette.TrySpin(Today, DailySpinCount);

        // 확인: 돌아갔고 더는 남지 않아야 한다.
        Assert.That(spun, Is.True);
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(0));
    }

    [Test]
    public void 횟수를_모두_쓴_뒤에는_돌아가지_않고_횟수도_늘지_않는다()
    {
        // 준비: 오늘 세 번 모두 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, Today);

        // 실행: 한 번 더 돌려 본다.
        bool spun = roulette.TrySpin(Today, DailySpinCount);

        // 확인: 돌아가지 않고 횟수도 그대로여야 한다.
        Assert.That(spun, Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
    }

    [Test]
    public void 어제_모두_쓴_상태에서_오늘_돌리면_오늘_첫_번째가_된다()
    {
        // 준비: 어제 세 번 모두 돌린 상태를 만든다.
        Roulette roulette = new Roulette(3, Yesterday);

        // 실행: 오늘 돌린다.
        bool spun = roulette.TrySpin(Today, DailySpinCount);

        // 확인: 어제 횟수가 넘어오지 않고 오늘 한 번 쓴 것이 되어야 한다.
        Assert.That(spun, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
        Assert.That(roulette.GetRemainingCount(Today, DailySpinCount), Is.EqualTo(2));
    }

    [Test]
    public void 자정_직전에_돌린_뒤_자정_직후에_돌리면_새_하루로_센다()
    {
        // 준비: 어제 23시 59분 59초에 한 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette();
        roulette.TrySpin(new DateTime(2026, 12, 8, 23, 59, 59), DailySpinCount);

        // 실행: 다음 날 0시에 돌린다.
        bool spun = roulette.TrySpin(new DateTime(2026, 12, 9, 0, 0, 0), DailySpinCount);

        // 확인: 새 하루라 다시 첫 번째가 되어야 한다.
        Assert.That(spun, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 하루_횟수를_줄인_뒤_저장값이_더_크면_돌아가지_않는다()
    {
        // 준비: 오늘 다섯 번 돌린 상태를 만든다.
        Roulette roulette = new Roulette(5, Today);

        // 실행과 확인: 하루 횟수가 3이면 더 돌릴 수 없다.
        Assert.That(roulette.TrySpin(Today, DailySpinCount), Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(5));
    }
}
