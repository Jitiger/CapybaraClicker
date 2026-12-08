using System;
using System.Globalization;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

// 출석 저장소가 계정마다 값을 올바로 쓰고 읽는지, 깨진 값을 되돌리는지 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string EmailA = "a@test.com";
    private const string EmailB = "b@test.com";

    private static readonly DateTime ClaimDate = new DateTime(2026, 3, 5);

    [SetUp]
    public void SetUp()
    {
        // 앞 테스트가 남긴 값이 섞이지 않게 비우고 시작한다.
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 쓴 키를 지워 실제 계정의 저장값과 섞이지 않게 한다.
        DeleteKeys(EmailA);
        DeleteKeys(EmailB);
    }

    [Test]
    public void 저장하면_계정별_키_두_개가_생긴다()
    {
        // 준비: A 계정의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 한 칸과 2026-03-05를 저장한다.
        repository.Save(new Attendance(1, ClaimDate));

        // 확인: 이메일이 앞에 붙은 키 두 개에 정수와 yyyy-MM-dd 글자가 들어 있어야 한다.
        Assert.That(PlayerPrefs.GetInt($"{EmailA}_Attendance_ClaimedCount", -1), Is.EqualTo(1));
        Assert.That(PlayerPrefs.GetString($"{EmailA}_Attendance_LastClaimDate"), Is.EqualTo("2026-03-05"));
    }

    [Test]
    public void 저장한_값을_같은_계정으로_불러오면_같은_값이_돌아온다()
    {
        // 준비: A 계정으로 세 칸과 날짜를 저장한다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
        repository.Save(new Attendance(3, ClaimDate));

        // 실행: 같은 계정으로 불러온다.
        Attendance loaded = repository.Load();

        // 확인: 저장하기 전과 같은 값이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(ClaimDate));
    }

    [Test]
    public void 날짜_형식이_다른_문화권에서도_같은_날짜로_왕복한다()
    {
        // 준비: 날짜를 다르게 적는 문화권으로 바꾼다.
        CultureInfo original = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");

        try
        {
            // 실행: 저장하고 다시 불러온다.
            PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);
            repository.Save(new Attendance(2, ClaimDate));
            Attendance loaded = repository.Load();

            // 확인: 저장된 글자도 날짜도 같아야 한다.
            Assert.That(PlayerPrefs.GetString($"{EmailA}_Attendance_LastClaimDate"), Is.EqualTo("2026-03-05"));
            Assert.That(loaded.LastClaimDate, Is.EqualTo(ClaimDate));
        }
        finally
        {
            // 정리: 문화권을 되돌린다.
            Thread.CurrentThread.CurrentCulture = original;
        }
    }

    [Test]
    public void 계정이_다르면_출석도_따로_진행된다()
    {
        // 준비: A 계정으로 세 칸을 저장한다.
        new PlayerPrefsAttendanceRepository(EmailA).Save(new Attendance(3, ClaimDate));

        // 실행: B 계정으로 불러온다.
        Attendance loadedB = new PlayerPrefsAttendanceRepository(EmailB).Load();

        // 확인: B는 처음 출석이고, A는 그대로 세 칸이어야 한다.
        Assert.That(loadedB.ClaimedCount, Is.EqualTo(0));
        Assert.That(loadedB.LastClaimDate, Is.Null);
        Assert.That(new PlayerPrefsAttendanceRepository(EmailA).Load().ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 저장값이_없으면_처음_출석이고_경고가_남지_않는다()
    {
        // 준비: 아무것도 저장하지 않은 계정의 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(EmailA);

        // 실행: 경고를 세면서 불러온다.
        int warningCount = CountWarnings(() => repository.Load(), out Attendance loaded);

        // 확인: 처음 출석이고 경고는 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
        Assert.That(warningCount, Is.EqualTo(0));
    }

    [Test]
    public void 받은_칸_수가_범위_밖이면_처음_출석으로_돌아가고_경고가_한_줄_남는다()
    {
        // 준비: 8칸이라는 있을 수 없는 값을 적어 둔다.
        WriteRaw(EmailA, 8, "2026-03-05");

        // 실행: 경고를 세면서 불러온다.
        int warningCount = CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);

        // 확인: 처음 출석으로 돌아가고 경고는 한 줄이어야 한다.
        AssertEmpty(loaded);
        Assert.That(warningCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수가_음수여도_처음_출석으로_돌아간다()
    {
        // 준비: -1칸을 적어 둔다.
        WriteRaw(EmailA, -1, "2026-03-05");

        // 실행과 확인: 처음 출석으로 돌아가야 한다.
        CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);
        AssertEmpty(loaded);
    }

    [Test]
    public void 날짜를_읽을_수_없으면_처음_출석으로_돌아간다()
    {
        // 준비: 날짜가 아닌 글자를 적어 둔다.
        WriteRaw(EmailA, 3, "not-a-date");

        // 실행과 확인: 처음 출석으로 돌아가야 한다.
        CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);
        AssertEmpty(loaded);
    }

    [Test]
    public void 받은_칸이_없는데_날짜가_있으면_처음_출석으로_돌아간다()
    {
        // 준비: 0칸인데 받은 날이 적혀 있는 어긋난 값을 적어 둔다.
        WriteRaw(EmailA, 0, "2026-03-05");

        // 실행과 확인: 처음 출석으로 돌아가야 한다.
        CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);
        AssertEmpty(loaded);
    }

    [Test]
    public void 한_칸_이상인데_날짜가_없으면_처음_출석으로_돌아간다()
    {
        // 준비: 세 칸인데 받은 날이 비어 있는 어긋난 값을 적어 둔다.
        WriteRaw(EmailA, 3, string.Empty);

        // 실행과 확인: 처음 출석으로 돌아가야 한다.
        CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);
        AssertEmpty(loaded);
    }

    [Test]
    public void 하나만_깨져도_두_값_모두_기본값이_된다()
    {
        // 준비: 칸 수는 바르고 날짜만 깨진 값을 적어 둔다.
        WriteRaw(EmailA, 3, "2026-13-45");

        // 실행과 확인: 칸 수까지 함께 기본값으로 돌아가 어긋난 상태가 남지 않아야 한다.
        CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);
        AssertEmpty(loaded);
    }

    [Test]
    public void 일곱_칸과_정상_날짜는_그대로_돌아온다()
    {
        // 준비: 한 바퀴를 다 채운 정상 값을 적어 둔다.
        WriteRaw(EmailA, 7, "2026-03-05");

        // 실행: 불러온다.
        int warningCount = CountWarnings(() => new PlayerPrefsAttendanceRepository(EmailA).Load(), out Attendance loaded);

        // 확인: 7 다음은 1이라 정상 흐름이므로 그대로 돌아오고 경고도 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(ClaimDate));
        Assert.That(warningCount, Is.EqualTo(0));
    }

    private static void AssertEmpty(Attendance attendance)
    {
        // 처음 출석은 0칸과 날짜 없음이다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    private static int CountWarnings(Func<Attendance> load, out Attendance loaded)
    {
        // 불러오는 동안 남은 경고만 센다.
        int count = 0;
        Application.LogCallback handler = (condition, stackTrace, type) =>
        {
            if (type == LogType.Warning)
            {
                count++;
            }
        };

        Application.logMessageReceived += handler;
        try
        {
            loaded = load();
        }
        finally
        {
            Application.logMessageReceived -= handler;
        }

        return count;
    }

    private static void WriteRaw(string email, int claimedCount, string lastClaimDate)
    {
        // 저장소를 거치지 않고 깨진 값을 직접 적어 둔다.
        PlayerPrefs.SetInt($"{email}_Attendance_ClaimedCount", claimedCount);
        PlayerPrefs.SetString($"{email}_Attendance_LastClaimDate", lastClaimDate);
        PlayerPrefs.Save();
    }

    private static void DeleteKeys(string email)
    {
        // 테스트가 쓴 키만 지운다.
        PlayerPrefs.DeleteKey($"{email}_Attendance_ClaimedCount");
        PlayerPrefs.DeleteKey($"{email}_Attendance_LastClaimDate");
        PlayerPrefs.Save();
    }
}
