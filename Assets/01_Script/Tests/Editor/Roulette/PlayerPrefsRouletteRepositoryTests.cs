using System;
using System.Globalization;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

// 룰렛 저장소가 계정마다 값을 올바로 쓰고 읽는지, 깨진 값을 되돌리는지 확인하는 테스트.
public class PlayerPrefsRouletteRepositoryTests
{
    private const string EmailA = "a@test.com";
    private const string EmailB = "b@test.com";

    private static readonly DateTime SpinDate = new DateTime(2026, 12, 9);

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
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(EmailA);

        // 실행: 두 번 돌린 2026-12-09 상태를 저장한다.
        repository.Save(new Roulette(2, SpinDate));

        // 확인: 이메일이 앞에 붙은 키 두 개에 정수와 yyyy-MM-dd 글자가 들어 있어야 한다.
        Assert.That(PlayerPrefs.GetInt($"{EmailA}_Roulette_UsedCount", -1), Is.EqualTo(2));
        Assert.That(PlayerPrefs.GetString($"{EmailA}_Roulette_LastSpinDate"), Is.EqualTo("2026-12-09"));
    }

    [Test]
    public void 저장한_값을_같은_계정으로_불러오면_같은_값이_돌아온다()
    {
        // 준비: A 계정으로 두 번 돌린 상태를 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new Roulette(2, SpinDate));

        // 실행: 새 저장소로 같은 계정의 값을 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 저장하기 전과 같은 값이어야 한다.
        Assert.That(loaded.UsedCount, Is.EqualTo(2));
        Assert.That(loaded.LastSpinDate, Is.EqualTo(SpinDate));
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
            PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(EmailA);
            repository.Save(new Roulette(1, SpinDate));
            Roulette loaded = repository.Load();

            // 확인: 저장된 글자도 날짜도 같아야 한다.
            Assert.That(PlayerPrefs.GetString($"{EmailA}_Roulette_LastSpinDate"), Is.EqualTo("2026-12-09"));
            Assert.That(loaded.LastSpinDate, Is.EqualTo(SpinDate));
        }
        finally
        {
            // 정리: 문화권을 되돌린다.
            Thread.CurrentThread.CurrentCulture = original;
        }
    }

    [Test]
    public void 저장값이_없으면_한_번도_돌리지_않은_상태다()
    {
        // 준비: 아무것도 저장하지 않은 계정의 저장소를 만든다.
        PlayerPrefsRouletteRepository repository = new PlayerPrefsRouletteRepository(EmailA);

        // 실행: 불러온다.
        Roulette loaded = repository.Load();

        // 확인: 0회와 날짜 없음이어야 한다.
        AssertEmpty(loaded);
    }

    [Test]
    public void 돌린_횟수가_음수면_기본값으로_돌아간다()
    {
        // 준비: -1회라는 있을 수 없는 값을 적어 둔다.
        WriteRaw(EmailA, -1, "2026-12-09");

        // 실행과 확인: 두 값 모두 기본값이어야 한다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 날짜를_읽을_수_없으면_기본값으로_돌아간다()
    {
        // 준비: 날짜가 아닌 글자를 적어 둔다.
        WriteRaw(EmailA, 2, "not-a-date");

        // 실행과 확인: 횟수까지 함께 기본값이 되어 어긋난 상태가 남지 않아야 한다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 한_번_이상_돌렸는데_날짜가_없으면_기본값으로_돌아간다()
    {
        // 준비: 두 번 돌렸는데 날짜가 비어 있는 어긋난 값을 적어 둔다.
        WriteRaw(EmailA, 2, string.Empty);

        // 실행과 확인: 두 값 모두 기본값이어야 한다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 돌린_적이_없는데_날짜가_있으면_기본값으로_돌아간다()
    {
        // 준비: 0회인데 날짜가 적혀 있는 어긋난 값을 적어 둔다.
        WriteRaw(EmailA, 0, "2026-12-09");

        // 실행과 확인: 두 값 모두 기본값이어야 한다.
        AssertEmpty(new PlayerPrefsRouletteRepository(EmailA).Load());
    }

    [Test]
    public void 하루_횟수보다_큰_저장값은_깨진_것으로_보지_않는다()
    {
        // 준비: 하루 횟수를 줄이기 전에 다섯 번 돌린 값을 적어 둔다.
        WriteRaw(EmailA, 5, "2026-12-09");

        // 실행: 불러온다.
        Roulette loaded = new PlayerPrefsRouletteRepository(EmailA).Load();

        // 확인: 그대로 돌아오고, 남은 횟수만 0으로 보인다.
        Assert.That(loaded.UsedCount, Is.EqualTo(5));
        Assert.That(loaded.GetRemainingCount(SpinDate, 3), Is.EqualTo(0));
    }

    [Test]
    public void 계정이_다르면_횟수도_따로_센다()
    {
        // 준비: A 계정으로 세 번 돌린 상태를 저장한다.
        new PlayerPrefsRouletteRepository(EmailA).Save(new Roulette(3, SpinDate));

        // 실행: B 계정으로 불러온다.
        Roulette loadedB = new PlayerPrefsRouletteRepository(EmailB).Load();

        // 확인: B는 처음 상태이고, A는 그대로 세 번이어야 한다.
        AssertEmpty(loadedB);
        Assert.That(new PlayerPrefsRouletteRepository(EmailA).Load().UsedCount, Is.EqualTo(3));
    }

    private static void AssertEmpty(Roulette roulette)
    {
        // 한 번도 돌리지 않은 상태는 0회와 날짜 없음이다.
        Assert.That(roulette.UsedCount, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.Null);
    }

    private static void WriteRaw(string email, int usedCount, string lastSpinDate)
    {
        // 저장소를 거치지 않고 깨진 값을 직접 적어 둔다.
        PlayerPrefs.SetInt($"{email}_Roulette_UsedCount", usedCount);
        PlayerPrefs.SetString($"{email}_Roulette_LastSpinDate", lastSpinDate);
        PlayerPrefs.Save();
    }

    private static void DeleteKeys(string email)
    {
        // 테스트가 쓴 키만 지운다.
        PlayerPrefs.DeleteKey($"{email}_Roulette_UsedCount");
        PlayerPrefs.DeleteKey($"{email}_Roulette_LastSpinDate");
        PlayerPrefs.Save();
    }
}
