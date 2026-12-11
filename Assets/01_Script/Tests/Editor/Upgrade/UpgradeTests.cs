using System;
using NUnit.Framework;
using UnityEngine;

// 업그레이드 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class UpgradeTests
{
    [Test]
    public void 레벨_0의_비용은_기본_비용이다()
    {
        // 준비: 기본 비용 10, 증가율 2인 기획 값으로 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 지금 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 증가율이 아직 곱해지지 않아 기본 비용 그대로여야 한다.
        Assert.That(cost, Is.EqualTo(10).Within(0.0001));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_증가율이_곱해진다()
    {
        // 준비: 같은 기획 값으로 레벨 1 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 1);

        // 실행: 지금 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용 10에 증가율 2가 한 번 곱해져야 한다.
        Assert.That(cost, Is.EqualTo(20).Within(0.0001));
    }

    [Test]
    public void 효과는_레벨당_효과_곱하기_레벨이다()
    {
        // 준비: 레벨당 효과 1인 기획 값으로 레벨 3 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 지금 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 1 × 레벨 3이어야 한다.
        Assert.That(effect, Is.EqualTo(3).Within(0.0001));
    }

    [Test]
    public void 최대_레벨에서는_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨 5인 기획 값으로 레벨 5 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 5);

        // 실행: 레벨을 올려 본다.
        bool result = upgrade.TryLevelUp();

        // 확인: 올리지 못했다고 답해야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비·실행·확인: 음수 레벨로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비·실행·확인: 최대 레벨 5를 넘는 레벨로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), 6));
    }

    private static UpgradeSpec CreateSpec()
    {
        // UpgradeSpec은 Inspector로만 값을 넣으므로, 테스트에서는 같은 모양의 JSON으로 만든다.
        return JsonUtility.FromJson<UpgradeSpec>(
            "{\"_type\":0,\"_costCurrencyType\":0,\"_baseCost\":10.0,\"_costGrowthRate\":2.0,\"_effectPerLevel\":1.0,\"_maxLevel\":5}");
    }
}
