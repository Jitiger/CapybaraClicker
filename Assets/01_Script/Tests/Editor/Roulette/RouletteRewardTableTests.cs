using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 룰렛 보상 표의 값과 검사 규칙, 가중치로 칸을 뽑는 규칙을 확인하는 테스트.
public class RouletteRewardTableTests
{
    // 기획 값이 들어 있는 실제 에셋의 자리.
    private const string AssetPath = "Assets/07_Data/RouletteRewardTable.asset";

    // 확정 스펙 3장의 기획 값.
    private static readonly double[] Amounts = { 1, 2, 3, 5, 10, 30 };
    private static readonly int[] Weights = { 35, 30, 20, 10, 4, 1 };

    [Test]
    public void 보상_표_에셋은_젬_1_2_3_5_10_30과_하루_횟수_3을_가진다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        RouletteRewardTableSO table = AssetDatabase.LoadAssetAtPath<RouletteRewardTableSO>(AssetPath);
        Assert.That(table, Is.Not.Null, $"{AssetPath}를 찾지 못했습니다.");

        // 실행과 확인: 여섯 칸의 보상과 가중치, 하루 횟수가 확정 스펙과 같아야 한다.
        for (int index = 0; index < Roulette.SlotCount; index++)
        {
            Assert.That(table.GetSlot(index).ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, Amounts[index])));
            Assert.That(table.GetSlot(index).Weight, Is.EqualTo(Weights[index]));
        }

        Assert.That(table.DailySpinCount, Is.EqualTo(3));
        Assert.That(RouletteRewardTableSO.Validate(table), Is.Empty);
    }

    [Test]
    public void 여섯_칸이_모두_바른_표는_검사를_통과한다()
    {
        // 준비: 기획 값 그대로의 표를 만든다.
        RouletteRewardTableSO table = CreateTable();

        // 실행: 검사한다.
        IReadOnlyList<string> problems = RouletteRewardTableSO.Validate(table);

        // 확인: 틀린 점이 하나도 없어야 한다.
        Assert.That(problems, Is.Empty);
    }

    [Test]
    public void 칸_수가_여섯이_아니면_검사에_걸린다()
    {
        // 준비: 다섯 칸짜리 표를 만든다.
        RouletteRewardTableSO table = CreateTable(slotCount: 5);

        // 실행과 확인: 칸 수 때문에 걸려야 한다.
        Assert.That(RouletteRewardTableSO.Validate(table), Has.Some.Contains("칸 수"));
    }

    [Test]
    public void 개수가_0_이하인_칸이_있으면_검사에_걸린다()
    {
        // 준비: 3번 칸의 개수만 0으로 바꾼 표를 만든다.
        RouletteRewardTableSO table = CreateTable(brokenIndex: 3, amount: 0);

        // 실행과 확인: 개수 때문에 걸려야 한다.
        Assert.That(RouletteRewardTableSO.Validate(table), Has.Some.Contains("개수"));
    }

    [Test]
    public void 가중치가_0_이하인_칸이_있으면_검사에_걸린다()
    {
        // 준비: 2번 칸의 가중치만 0으로 바꾼 표를 만든다.
        RouletteRewardTableSO table = CreateTable(brokenIndex: 2, weight: 0);

        // 실행과 확인: 가중치 때문에 걸려야 한다.
        Assert.That(RouletteRewardTableSO.Validate(table), Has.Some.Contains("가중치"));
    }

    [Test]
    public void 종류가_골드나_젬이_아닌_칸이_있으면_검사에_걸린다()
    {
        // 준비: 1번 칸의 종류만 Count로 바꾼 표를 만든다.
        RouletteRewardTableSO table = CreateTable(brokenIndex: 1, type: CurrencyType.Count);

        // 실행과 확인: 종류 때문에 걸려야 한다.
        Assert.That(RouletteRewardTableSO.Validate(table), Has.Some.Contains("종류"));
    }

    [Test]
    public void 하루_횟수가_1_미만이면_검사에_걸린다()
    {
        // 준비: 하루 횟수가 0인 표를 만든다.
        RouletteRewardTableSO table = CreateTable(dailySpinCount: 0);

        // 실행과 확인: 하루 횟수 때문에 걸려야 한다.
        Assert.That(RouletteRewardTableSO.Validate(table), Has.Some.Contains("하루 횟수"));
    }

    [Test]
    public void 표가_연결되지_않으면_검사에_걸린다()
    {
        // 실행과 확인: 연결되지 않은 표는 검사에서 걸려야 한다.
        Assert.That(RouletteRewardTableSO.Validate(null), Has.Some.Contains("연결"));
    }

    [Test]
    public void 칸_하나는_종류와_개수를_가진_재화로_바뀐다()
    {
        // 준비: 개수 5에 종류가 젬인 칸을 만든다.
        RouletteRewardTableSO table = CreateTable(brokenIndex: 0, amount: 5, type: CurrencyType.Gem);

        // 실행과 확인: 젬 5가 되어야 한다.
        Assert.That(table.GetSlot(0).ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 표에_없는_칸을_물으면_예외가_난다()
    {
        // 준비: 여섯 칸짜리 바른 표를 만든다.
        RouletteRewardTableSO table = CreateTable();

        // 실행과 확인: 0~5 밖의 칸은 물어볼 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetSlot(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetSlot(Roulette.SlotCount));
    }

    [Test]
    public void 가중치_합은_모든_칸의_가중치를_더한_값이다()
    {
        // 준비: 기획 값 그대로의 표를 만든다.
        RouletteRewardTableSO table = CreateTable();

        // 실행과 확인: 35+30+20+10+4+1 = 100이다.
        Assert.That(Roulette.GetTotalWeight(table.Slots), Is.EqualTo(100));
    }

    [TestCase(0.0, 0)]
    [TestCase(34.999, 0)]
    [TestCase(35.0, 1)]
    [TestCase(65.0, 2)]
    [TestCase(85.0, 3)]
    [TestCase(95.0, 4)]
    [TestCase(99.999, 5)]
    public void 뽑기_값이_속한_가중치_구간의_칸이_뽑힌다(double roll, int expectedIndex)
    {
        // 준비: 가중치 35·30·20·10·4·1인 표를 만든다.
        RouletteRewardTableSO table = CreateTable();

        // 실행과 확인: 구간의 첫 값과 끝 값, 경계 값이 모두 제 칸으로 가야 한다.
        Assert.That(Roulette.PickSlotIndex(table.Slots, roll), Is.EqualTo(expectedIndex));
    }

    [TestCase(-0.001)]
    [TestCase(100.0)]
    public void 뽑기_값이_범위_밖이면_예외가_난다(double roll)
    {
        // 준비: 가중치 합이 100인 표를 만든다.
        RouletteRewardTableSO table = CreateTable();

        // 실행과 확인: 0 이상 100 미만이 아니면 칸을 고를 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => Roulette.PickSlotIndex(table.Slots, roll));
    }

    [Test]
    public void 가중치_합이_100이_아니어도_구간이_맞는다()
    {
        // 준비: 가중치가 모두 1이라 합이 6인 표를 만든다.
        RouletteRewardTableSO table = CreateTable(weights: new[] { 1, 1, 1, 1, 1, 1 });

        // 실행과 확인: 합이 6일 때 3.5는 네 번째 칸(3번)에 든다.
        Assert.That(Roulette.GetTotalWeight(table.Slots), Is.EqualTo(6));
        Assert.That(Roulette.PickSlotIndex(table.Slots, 3.5), Is.EqualTo(3));
    }

    private static RouletteRewardTableSO CreateTable(
        int slotCount = Roulette.SlotCount,
        int dailySpinCount = 3,
        int brokenIndex = -1,
        double? amount = null,
        int? weight = null,
        CurrencyType? type = null,
        int[] weights = null)
    {
        // 기획 값은 Inspector로만 넣으므로, 테스트에서는 같은 모양의 JSON으로 만든다.
        List<string> slots = new List<string>();
        for (int index = 0; index < slotCount; index++)
        {
            // 고른 칸의 값만 바꾸고 나머지는 기획 값 그대로 둔다. 그래야 그 칸의 그 값 때문에 걸린 것을 알 수 있다.
            bool isBroken = index == brokenIndex;
            int[] slotWeights = weights ?? Weights;

            int slotType = (int)(isBroken && type != null ? type.Value : CurrencyType.Gem);
            double slotAmount = isBroken && amount != null ? amount.Value : Amounts[index % Amounts.Length];
            int slotWeight = isBroken && weight != null ? weight.Value : slotWeights[index % slotWeights.Length];

            slots.Add($"{{\"_type\":{slotType},\"_amount\":{slotAmount},\"_weight\":{slotWeight}}}");
        }

        RouletteRewardTableSO table = ScriptableObject.CreateInstance<RouletteRewardTableSO>();
        JsonUtility.FromJsonOverwrite(
            $"{{\"_slots\":[{string.Join(",", slots)}],\"_dailySpinCount\":{dailySpinCount}}}",
            table);
        return table;
    }
}
