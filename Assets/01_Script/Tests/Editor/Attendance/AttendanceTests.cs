using System;
using NUnit.Framework;

// 출석 엔티티가 정해 둔 연속 규칙을 지키는지 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Day1 = new DateTime(2026, 1, 1);

    [Test]
    public void 처음_접속하면_1일차가_열린다()
    {
        // 준비: 한 번도 출석하지 않은 기록으로 만든다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);

        // 실행: 오늘 접속을 기록한다.
        bool changed = attendance.Visit(Day1);

        // 확인: 1일차가 열리고 아직 받은 칸은 없어야 한다.
        Assert.That(changed, Is.True);
        Assert.That(attendance.CurrentDay, Is.EqualTo(1));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(0));
        Assert.That(attendance.HasUnclaimed, Is.True);
    }

    [Test]
    public void 같은_날_다시_접속해도_칸이_열리지_않는다()
    {
        // 준비: 오늘 이미 출석한 상태를 만든다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        attendance.Visit(Day1);

        // 실행: 같은 날 시각만 바꿔 다시 접속한다.
        bool changed = attendance.Visit(Day1.AddHours(23));

        // 확인: 상태가 바뀌지 않고 1일차 그대로여야 한다.
        Assert.That(changed, Is.False);
        Assert.That(attendance.CurrentDay, Is.EqualTo(1));
    }

    [Test]
    public void 어제_접속했으면_다음_칸이_열린다()
    {
        // 준비: 1일차를 받고 하루를 보낸다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        attendance.Visit(Day1);
        attendance.TryClaimAll();

        // 실행: 다음 날 접속한다.
        attendance.Visit(Day1.AddDays(1));

        // 확인: 2일차가 열리고 받은 칸은 1일차 그대로여야 한다.
        Assert.That(attendance.CurrentDay, Is.EqualTo(2));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(1));
    }

    [Test]
    public void 하루를_건너뛰면_1일차로_돌아간다()
    {
        // 준비: 사흘 연속 접속해 3일차까지 열고 모두 받는다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        attendance.Visit(Day1);
        attendance.Visit(Day1.AddDays(1));
        attendance.Visit(Day1.AddDays(2));
        attendance.TryClaimAll();

        // 실행: 하루를 건너뛰고 이틀 뒤에 접속한다.
        attendance.Visit(Day1.AddDays(4));

        // 확인: 연속이 끊겨 1일차부터 다시 시작해야 한다.
        Assert.That(attendance.CurrentDay, Is.EqualTo(1));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(0));
    }

    [Test]
    public void 받지_않아도_접속만_하면_연속이_이어진다()
    {
        // 준비: 1일차를 받지 않은 채로 둔다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        attendance.Visit(Day1);

        // 실행: 보상을 받지 않고 다음 날 접속한다.
        attendance.Visit(Day1.AddDays(1));

        // 확인: 2일차가 열리고 1·2일차 두 칸이 받을 것으로 쌓여야 한다.
        Assert.That(attendance.CurrentDay, Is.EqualTo(2));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(0));
        Assert.That(attendance.IsReady(1), Is.True);
        Assert.That(attendance.IsReady(2), Is.True);
    }

    [Test]
    public void 쌓인_보상은_한_번에_모두_받는다()
    {
        // 준비: 사흘 연속 접속해 세 칸을 쌓는다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        attendance.Visit(Day1);
        attendance.Visit(Day1.AddDays(1));
        attendance.Visit(Day1.AddDays(2));

        // 실행: 한 번에 모두 받는다.
        bool claimed = attendance.TryClaimAll();

        // 확인: 세 칸이 모두 받은 칸이 되고 더 받을 것이 없어야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedDay, Is.EqualTo(3));
        Assert.That(attendance.HasUnclaimed, Is.False);
        Assert.That(attendance.IsClaimed(3), Is.True);
    }

    [Test]
    public void 받을_것이_없으면_수령이_실패한다()
    {
        // 준비: 1일차를 받아 받을 것이 없는 상태로 만든다.
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        attendance.Visit(Day1);
        attendance.TryClaimAll();

        // 실행: 한 번 더 받아 본다.
        bool claimed = attendance.TryClaimAll();

        // 확인: 실패하고 받은 일차도 그대로여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedDay, Is.EqualTo(1));
    }

    [Test]
    public void 마지막_일차까지_모두_받고_다음_날_접속하면_1일차부터_다시_시작한다()
    {
        // 준비: 이레 연속 접속해 7일차를 열고 모두 받는다.
        Attendance attendance = VisitDays(Attendance.TotalDays);
        attendance.TryClaimAll();

        // 실행: 여드레째에 접속한다.
        attendance.Visit(Day1.AddDays(Attendance.TotalDays));

        // 확인: 새 주기가 1일차부터 시작해야 한다.
        Assert.That(attendance.CurrentDay, Is.EqualTo(1));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(0));
    }

    [Test]
    public void 마지막_일차에서_받지_않았으면_칸이_더_열리지_않고_기다린다()
    {
        // 준비: 이레 연속 접속하되 한 번도 받지 않는다.
        Attendance attendance = VisitDays(Attendance.TotalDays);

        // 실행: 여드레째에 접속한다.
        attendance.Visit(Day1.AddDays(Attendance.TotalDays));

        // 확인: 7일차에 머물러 쌓인 보상이 사라지지 않아야 한다.
        Assert.That(attendance.CurrentDay, Is.EqualTo(Attendance.TotalDays));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(0));
        Assert.That(attendance.IsReady(Attendance.TotalDays), Is.True);
    }

    [Test]
    public void 기기_시간을_과거로_돌리면_출석으로_세지_않는다()
    {
        // 준비: 이틀 연속 접속해 2일차를 열고 모두 받는다.
        Attendance attendance = VisitDays(2);
        attendance.TryClaimAll();

        // 실행: 기기 시간을 하루 전으로 돌리고 접속한다.
        bool changed = attendance.Visit(Day1);

        // 확인: 상태가 바뀌지 않아 같은 보상을 다시 받을 수 없어야 한다.
        Assert.That(changed, Is.False);
        Assert.That(attendance.CurrentDay, Is.EqualTo(2));
        Assert.That(attendance.ClaimedDay, Is.EqualTo(2));
        Assert.That(attendance.HasUnclaimed, Is.False);
    }

    [Test]
    public void 기록으로_만들면_저장하기_전과_같은_상태가_된다()
    {
        // 준비: 사흘 연속 접속해 두 칸을 받은 상태를 만든다.
        Attendance attendance = VisitDays(3);
        attendance.TryClaimAll();

        // 실행: 기록으로 바꿨다가 다시 엔티티로 만든다. 저장하고 불러오는 길과 같다.
        Attendance restored = new Attendance(attendance.ToRecord());

        // 확인: 세 칸이 모두 같아야 한다.
        Assert.That(restored.CurrentDay, Is.EqualTo(attendance.CurrentDay));
        Assert.That(restored.ClaimedDay, Is.EqualTo(attendance.ClaimedDay));
        Assert.That(restored.LastVisitDate, Is.EqualTo(attendance.LastVisitDate));
    }

    [Test]
    public void 열리지_않은_칸을_받은_기록은_만들_수_없다()
    {
        // 준비·실행·확인: 2일차까지 열렸는데 3일차를 받았다는 기록은 규칙을 어긴다.
        Assert.That(() => new AttendanceRecord(Day1, 2, 3), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    // 1일차부터 하루씩 이어서 접속한 상태를 만든다.
    private static Attendance VisitDays(int days)
    {
        Attendance attendance = new Attendance(AttendanceRecord.Empty);
        for (int i = 0; i < days; i++)
        {
            attendance.Visit(Day1.AddDays(i));
        }

        return attendance;
    }
}
