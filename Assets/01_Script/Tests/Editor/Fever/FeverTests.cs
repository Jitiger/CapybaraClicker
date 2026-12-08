using System;
using NUnit.Framework;
using UnityEngine;

// 피버 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class FeverTests
{
    // 확정 스펙 3장의 값(30번 · 10초 · 2배)으로 만든 피버.
    private static Fever CreateFever()
    {
        return new Fever(CreateSpec(30, 10f, 2f));
    }

    // 기획 값은 Inspector로만 넣으므로, 테스트에서는 같은 모양의 JSON으로 만든다.
    private static FeverSpec CreateSpec(int requiredClicks, float durationSeconds, float damageMultiplier)
    {
        FeverSpec spec = new FeverSpec();
        JsonUtility.FromJsonOverwrite(
            $"{{\"_requiredClicks\":{requiredClicks},\"_durationSeconds\":{durationSeconds},\"_damageMultiplier\":{damageMultiplier}}}",
            spec);
        return spec;
    }

    // 손 클릭을 count번 모은 피버를 돌려준다.
    private static Fever ChargedFever(int count)
    {
        Fever fever = CreateFever();
        for (int i = 0; i < count; i++)
        {
            fever.TryCharge();
        }

        return fever;
    }

    [Test]
    public void 한_번_모으면_모은_수가_1이_되고_참을_돌려준다()
    {
        // 준비: 아무것도 모으지 않은 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 한 번 모은다.
        bool result = fever.TryCharge();

        // 확인: 모은 수가 1이고 피버는 아직 꺼져 있어야 한다.
        Assert.That(result, Is.True);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 한_번_모은_게이지_비율은_삼십분의_일이다()
    {
        // 준비와 실행: 한 번만 모은다.
        Fever fever = ChargedFever(1);

        // 확인: 모은 수를 필요한 수로 나눈 값이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / 30f).Within(0.0001f));
    }

    [Test]
    public void 게이지_글자는_내림한_퍼센트다()
    {
        // 확인: 모으기 전에는 0%, 한 번 모으면 3%여야 한다.
        Assert.That(CreateFever().PercentText, Is.EqualTo("0%"));
        Assert.That(ChargedFever(1).PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 필요한_클릭_수가_0_이하면_만들_수_없다()
    {
        // 실행과 확인: 0이나 음수로는 만들 수 없어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(0, 10f, 2f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(-1, 10f, 2f)));
    }

    [Test]
    public void 기획_값이_없으면_만들_수_없다()
    {
        // 실행과 확인: 기획 값이 비었으면 만들 수 없어야 한다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    [Test]
    public void 서른_번째를_모으면_피버가_켜지고_남은_시간이_10초다()
    {
        // 준비: 스물아홉 번 모은 피버를 만든다.
        Fever fever = ChargedFever(29);

        // 실행: 한 번 더 모은다.
        fever.TryCharge();

        // 확인: 피버가 켜지고 남은 시간이 지속 시간과 같아야 한다.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10f).Within(0.0001f));
    }

    [Test]
    public void 피버를_켜는_클릭_직전까지는_배수가_1이다()
    {
        // 준비: 스물아홉 번 모은 피버를 만든다.
        Fever fever = ChargedFever(29);

        // 확인: 아직 켜지지 않았으므로 배수는 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1f));

        // 실행과 확인: 켠 뒤에는 2가 되어야 한다.
        fever.TryCharge();
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2f));
    }

    [Test]
    public void 피버_중에는_더_모이지_않고_거짓을_돌려준다()
    {
        // 준비: 피버를 켠다.
        Fever fever = ChargedFever(30);

        // 실행: 피버 중에 한 번 더 모아 본다.
        bool result = fever.TryCharge();

        // 확인: 거부되고 모은 수가 그대로여야 한다.
        Assert.That(result, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(30));
    }

    [Test]
    public void 피버_중_게이지_글자는_MAX다()
    {
        // 준비와 확인: 피버 중에는 퍼센트 대신 MAX!를 적는다.
        Assert.That(ChargedFever(30).PercentText, Is.EqualTo("MAX!"));
    }

    [Test]
    public void 지속_시간이_0_이하면_만들_수_없다()
    {
        // 실행과 확인: 0이나 음수 초로는 만들 수 없어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(30, 0f, 2f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(30, -1f, 2f)));
    }

    [Test]
    public void 대미지_배수가_1_이하면_만들_수_없다()
    {
        // 실행과 확인: 1배 이하로는 만들 수 없어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(30, 10f, 1f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fever(CreateSpec(30, 10f, 0.5f)));
    }

    [Test]
    public void 피버_중_시간이_흐르면_남은_시간과_게이지가_줄어든다()
    {
        // 준비: 피버를 켠다.
        Fever fever = ChargedFever(30);

        // 실행: 4초를 흘린다.
        bool changed = fever.Tick(4f);

        // 확인: 6초가 남고 게이지는 0.6이어야 한다.
        Assert.That(changed, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(6f).Within(0.0001f));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.6f).Within(0.0001f));
    }

    [Test]
    public void 지속_시간이_다_지나면_피버가_끝나고_게이지가_빈다()
    {
        // 준비: 피버를 켠다.
        Fever fever = ChargedFever(30);

        // 실행: 지속 시간만큼 흘린다.
        fever.Tick(10f);

        // 확인: 피버가 꺼지고 모은 수와 남은 시간이 0이어야 한다.
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(0));
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0f));
        Assert.That(fever.PercentText, Is.EqualTo("0%"));
    }

    [Test]
    public void 피버가_끝난_뒤에는_다시_모으기_시작한다()
    {
        // 준비: 피버를 켜고 끝낸다.
        Fever fever = ChargedFever(30);
        fever.Tick(10f);

        // 실행: 한 번 모은다.
        fever.TryCharge();

        // 확인: 1부터 다시 모여야 한다.
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
        Assert.That(fever.PercentText, Is.EqualTo("3%"));
    }

    [Test]
    public void 피버_중이_아니면_시간이_흘러도_바뀌지_않는다()
    {
        // 준비: 한 번만 모은 피버를 만든다.
        Fever fever = ChargedFever(1);

        // 실행: 1초를 흘린다.
        bool changed = fever.Tick(1f);

        // 확인: 아무것도 바뀌지 않아야 한다.
        Assert.That(changed, Is.False);
        Assert.That(fever.ChargedCount, Is.EqualTo(1));
    }

    [Test]
    public void 흘린_시간이_0_이하면_남은_시간이_그대로다()
    {
        // 준비: 피버를 켠다.
        Fever fever = ChargedFever(30);

        // 실행과 확인: 0초나 음수 초는 아무것도 바꾸지 않아야 한다.
        Assert.That(fever.Tick(0f), Is.False);
        Assert.That(fever.Tick(-1f), Is.False);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(10f).Within(0.0001f));
    }
}
