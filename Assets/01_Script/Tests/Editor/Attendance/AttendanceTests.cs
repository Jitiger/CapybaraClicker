using System;
using NUnit.Framework;

// 출석 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class AttendanceTests
{
    // 판정에 쓰는 기준 날짜. 규칙은 오늘 날짜를 인자로 받으므로 기기 시계를 쓰지 않는다.
    private static readonly DateTime Today = new DateTime(2026, 3, 5);

    [Test]
    public void 처음_출석하면_받을_수_있고_오늘_받을_칸은_1이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행과 확인: 받을 수 있고, 오늘 받을 칸은 1이며, 체크로 보일 칸은 없어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 오늘_이미_받았으면_받을_수_없고_받은_칸만_체크로_보인다()
    {
        // 준비: 세 칸을 오늘 받은 출석을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행과 확인: 받을 수 없고, 오늘 받을 칸이 없으며, 체크는 세 칸이어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.False);
        Assert.That(attendance.GetClaimableDay(Today), Is.Null);
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(3));
    }

    [Test]
    public void 어제_받았으면_그다음_칸을_받을_수_있다()
    {
        // 준비: 세 칸을 어제 받은 출석을 만든다.
        Attendance attendance = new Attendance(3, Today.AddDays(-1));

        // 실행과 확인: 받을 수 있고, 오늘 받을 칸은 4이며, 체크는 아직 세 칸이어야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(4));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(3));
    }

    [Test]
    public void 마지막_수령일이_오늘이_아니면_과거든_미래든_받을_수_있다()
    {
        // 준비: 마지막으로 받은 날이 과거인 출석과 미래인 출석을 만든다.
        Attendance past = new Attendance(2, Today.AddDays(-10));
        Attendance future = new Attendance(2, Today.AddDays(10));

        // 실행과 확인: 둘 다 받을 수 있어야 한다. 시계 조작 방어는 넣지 않는다.
        Assert.That(past.CanClaim(Today), Is.True);
        Assert.That(future.CanClaim(Today), Is.True);
    }

    [Test]
    public void 처음_출석에서_수령하면_한_칸이_되고_오늘은_더_받을_수_없다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 날짜로 수령한다.
        bool result = attendance.TryClaim(Today);

        // 확인: 한 칸이 되고 받은 날이 오늘이며 더 받을 수 없어야 한다.
        Assert.That(result, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 같은_날_두_번째_수령은_거부되고_상태가_그대로다()
    {
        // 준비: 두 칸을 오늘 받은 출석을 만든다.
        Attendance attendance = new Attendance(2, Today);

        // 실행: 같은 날 한 번 더 받아 본다.
        bool result = attendance.TryClaim(Today);

        // 확인: 거부되고 두 값 모두 그대로여야 한다.
        Assert.That(result, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 어제_한_칸을_받았으면_오늘_수령해_두_칸이_된다()
    {
        // 준비: 한 칸을 어제 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 두 칸이 되어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void 하루를_걸러도_진행이_유지되어_그다음_칸이_열린다()
    {
        // 준비: 두 칸을 사흘 전에 받은 출석을 만든다.
        Attendance attendance = new Attendance(2, Today.AddDays(-3));

        // 실행과 확인: 1일차로 돌아가지 않고 세 번째 칸이 열려야 한다.
        Assert.That(attendance.CanClaim(Today), Is.True);
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(3));
    }

    [Test]
    public void 자정_직전에는_받을_수_없고_자정_직후에는_받을_수_있다()
    {
        // 준비: 어느 날 0시에 받은 출석을 만든다.
        Attendance attendance = new Attendance(1, Today);

        // 실행과 확인: 같은 날 23시 59분 59초에는 받을 수 없어야 한다.
        Assert.That(attendance.CanClaim(Today.AddHours(23).AddMinutes(59).AddSeconds(59)), Is.False);

        // 확인: 다음 날 0시에는 받을 수 있어야 한다.
        Assert.That(attendance.CanClaim(Today.AddDays(1)), Is.True);
    }

    [Test]
    public void 여섯_칸에서_수령하면_일곱_칸이_되고_체크도_일곱이다()
    {
        // 준비: 여섯 칸을 어제 받은 출석을 만든다.
        Attendance attendance = new Attendance(6, Today.AddDays(-1));

        // 실행: 오늘 수령한다.
        attendance.TryClaim(Today);

        // 확인: 한 바퀴를 채워 일곱 칸이 체크로 보이고 더 받을 수 없어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(7));
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 일곱_칸을_오늘_받았으면_일곱_칸이_모두_체크로_보인다()
    {
        // 준비: 일곱 칸을 오늘 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행과 확인: 체크는 일곱이고 받을 수 없으며 오늘 받을 칸이 없어야 한다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(7));
        Assert.That(attendance.CanClaim(Today), Is.False);
        Assert.That(attendance.GetClaimableDay(Today), Is.Null);
    }

    [Test]
    public void 일곱_칸을_어제_받았으면_체크가_비고_새_바퀴의_1일차가_열린다()
    {
        // 준비: 일곱 칸을 어제 받은 출석을 만든다.
        Attendance attendance = new Attendance(7, Today.AddDays(-1));

        // 실행과 확인: 체크는 비고 1일차가 오늘 받을 칸이어야 한다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
        Assert.That(attendance.CanClaim(Today), Is.True);

        // 실행: 새 바퀴의 1일차를 받는다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 1로 돌아가야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수가_범위_밖이면_만들_수_없다()
    {
        // 실행과 확인: 0~7 밖의 칸 수로는 만들 수 없어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8, Today));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, Today));
    }

    [Test]
    public void 칸_수와_날짜가_어긋나면_만들_수_없다()
    {
        // 실행과 확인: 0칸인데 날짜가 있거나, 한 칸 이상인데 날짜가 없으면 만들 수 없어야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(0, Today));
        Assert.Throws<ArgumentException>(() => new Attendance(3, null));
    }
}
