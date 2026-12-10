using System;
using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 피버 엔티티의 규칙(게이지 모으기, 피버 시작, 시간 흐름, 기획 값 검증)을 확인하는 테스트.
public class FeverTests
{
    // 기획 값이 들어 있는 실제 에셋의 자리.
    private const string AssetPath = "Assets/07_Data/FeverSpec.asset";

    // 기획 값의 기본 수치.
    private const int RequiredClicks = 30;
    private const float DurationSeconds = 10f;
    private const double DamageMultiplier = 2d;

    [Test]
    public void 기획_값_에셋은_30번과_10초와_2배를_가진다()
    {
        // 준비: 실제 기획 값 에셋을 읽는다.
        FeverSpecSO asset = AssetDatabase.LoadAssetAtPath<FeverSpecSO>(AssetPath);
        Assert.That(asset, Is.Not.Null, $"{AssetPath}를 찾지 못했습니다.");

        // 실행과 확인: 확정 스펙 3장의 값과 같고, 그 값으로 피버를 만들 수 있어야 한다.
        Assert.That(asset.Spec.RequiredClicks, Is.EqualTo(RequiredClicks));
        Assert.That(asset.Spec.DurationSeconds, Is.EqualTo(DurationSeconds).Within(0.0001f));
        Assert.That(asset.Spec.DamageMultiplier, Is.EqualTo(DamageMultiplier));
        Assert.DoesNotThrow(() => new Fever(asset.Spec));
    }

    [Test]
    public void 한_번_모으면_모은_수가_하나_오른다()
    {
        // 준비: 아무것도 모으지 않은 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 한 번 모은다.
        bool charged = fever.TryCharge();

        // 확인: 모였다고 답하고 모은 수가 1이어야 한다.
        Assert.That(charged, Is.True);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
    }

    [Test]
    public void 한_번_모으면_게이지_비율이_삼십분의_일이다()
    {
        // 준비: 한 번 모은 피버를 만든다.
        Fever fever = CreateFever();
        fever.TryCharge();

        // 실행과 확인: 30번 가운데 한 번이므로 1/30이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / RequiredClicks).Within(0.0001f));
    }

    [Test]
    public void 한_번_모으면_내림한_비율인_3퍼센트로_적는다()
    {
        // 준비: 한 번 모은 피버를 만든다.
        Fever fever = CreateFever();
        fever.TryCharge();

        // 실행과 확인: 3.33…%를 내림해 3%로 적어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 아무것도_모으지_않았으면_0퍼센트로_적는다()
    {
        // 준비: 아무것도 모으지 않은 피버를 만든다.
        Fever fever = CreateFever();

        // 실행과 확인: 0%여야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f).Within(0.0001f));
    }

    [Test]
    public void 필요한_클릭_수가_1_미만인_기획_값이면_만들_수_없다()
    {
        // 실행과 확인: 0번에 차는 피버는 있을 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(requiredClicks: 0)));
    }

    [Test]
    public void 기획_값이_없으면_만들_수_없다()
    {
        // 실행과 확인: 기획 값 없이는 규칙을 세울 수 없다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    [Test]
    public void 마지막_한_번을_모으면_피버가_시작되고_남은_시간이_지속_시간이_된다()
    {
        // 준비: 한 번만 남기고 모은 피버를 만든다.
        Fever fever = CreateFever();
        Charge(fever, RequiredClicks - 1);

        // 실행: 마지막 한 번을 모은다.
        fever.TryCharge();

        // 확인: 그 자리에서 피버가 켜지고 10초가 주어져야 한다.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(DurationSeconds).Within(0.0001f));
    }

    [Test]
    public void 피버를_켜는_클릭_직전까지는_배수가_1이다()
    {
        // 준비: 한 번만 남기고 모은 피버를 만든다.
        Fever fever = CreateFever();
        Charge(fever, RequiredClicks - 1);

        // 실행과 확인: 아직 피버가 아니므로 평소 대미지여야 한다(R4).
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 피버_중에는_배수가_2다()
    {
        // 준비: 피버를 켠다.
        Fever fever = CreateActiveFever();

        // 실행과 확인: 대미지와 골드가 두 배가 되어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DamageMultiplier));
    }

    [Test]
    public void 피버_중에는_눌러도_게이지가_더_차지_않는다()
    {
        // 준비: 피버를 켠다.
        Fever fever = CreateActiveFever();
        int chargedBefore = fever.ChargedCount;

        // 실행: 한 번 더 모아 본다.
        bool charged = fever.TryCharge();

        // 확인: 모이지 않았다고 답하고 모은 수도 그대로여야 한다(R6).
        Assert.That(charged, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(chargedBefore));
    }

    [Test]
    public void 피버_중에는_MAX로_적는다()
    {
        // 준비: 피버를 켠다.
        Fever fever = CreateActiveFever();

        // 실행과 확인: 숫자 대신 MAX!를 적어야 한다.
        Assert.That(fever.PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void 지속_시간이_0_이하인_기획_값이면_만들_수_없다()
    {
        // 실행과 확인: 0초짜리 피버는 있을 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(durationSeconds: 0f)));
    }

    [Test]
    public void 대미지_배수가_1_이하인_기획_값이면_만들_수_없다()
    {
        // 실행과 확인: 1배는 피버가 아니다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(damageMultiplier: 1d)));
    }

    [Test]
    public void 피버_중_시간이_흐르면_남은_시간과_게이지가_줄어든다()
    {
        // 준비: 피버를 켠다.
        Fever fever = CreateActiveFever();

        // 실행: 4초를 흘린다.
        bool changed = fever.Tick(4f);

        // 확인: 6초가 남고 게이지는 0.6이어야 한다(R7).
        Assert.That(changed, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(6f).Within(0.0001f));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.6f).Within(0.0001f));
    }

    [Test]
    public void 지속_시간이_모두_흐르면_피버가_끝나고_게이지가_빈다()
    {
        // 준비: 피버를 켠다.
        Fever fever = CreateActiveFever();

        // 실행: 10초를 흘린다.
        fever.Tick(DurationSeconds);

        // 확인: 피버가 꺼지고 모은 수와 남은 시간이 0이어야 한다(R8).
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0f).Within(0.0001f));
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 피버가_끝난_뒤에는_다시_모이기_시작한다()
    {
        // 준비: 피버를 켜고 끝낸다.
        Fever fever = CreateActiveFever();
        fever.Tick(DurationSeconds);

        // 실행: 다시 한 번 모은다.
        bool charged = fever.TryCharge();

        // 확인: 0부터 다시 모여야 한다(R8).
        Assert.That(charged, Is.True);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 피버_중이_아니면_시간을_흘려도_아무것도_바뀌지_않는다()
    {
        // 준비: 한 번만 모은 피버를 만든다.
        Fever fever = CreateFever();
        fever.TryCharge();

        // 실행: 1초를 흘린다.
        bool changed = fever.Tick(1f);

        // 확인: 바뀐 것이 없다고 답하고 모은 수도 그대로여야 한다.
        Assert.That(changed, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0f).Within(0.0001f));
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    public void 흐른_시간이_0_이하면_남은_시간이_그대로다(float seconds)
    {
        // 준비: 피버를 켠다.
        Fever fever = CreateActiveFever();

        // 실행: 흐르지 않은 시간을 넣는다.
        bool changed = fever.Tick(seconds);

        // 확인: 바뀐 것이 없다고 답하고 남은 시간도 그대로여야 한다.
        Assert.That(changed, Is.False);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(DurationSeconds).Within(0.0001f));
    }

    private static Fever CreateFever()
    {
        // 기획 값 그대로의 피버를 만든다.
        return new Fever(CreateSpec());
    }

    private static Fever CreateActiveFever()
    {
        // 필요한 만큼 모아 피버를 켜 둔다.
        Fever fever = CreateFever();
        Charge(fever, RequiredClicks);
        return fever;
    }

    private static void Charge(Fever fever, int count)
    {
        // 손 클릭을 count번 모은다.
        for (int i = 0; i < count; i++)
        {
            fever.TryCharge();
        }
    }

    private static FeverSpec CreateSpec(
        int requiredClicks = RequiredClicks,
        float durationSeconds = DurationSeconds,
        double damageMultiplier = DamageMultiplier)
    {
        // 기획 값은 Inspector로만 넣으므로, 테스트에서는 같은 모양의 JSON으로 만든다.
        string json = string.Format(
            CultureInfo.InvariantCulture,
            "{{\"_requiredClicks\":{0},\"_durationSeconds\":{1},\"_damageMultiplier\":{2}}}",
            requiredClicks,
            durationSeconds,
            damageMultiplier);
        return JsonUtility.FromJson<FeverSpec>(json);
    }
}
