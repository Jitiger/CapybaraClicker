using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 출석 보상 표의 값과 검사 규칙을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    // 기획 값이 들어 있는 실제 에셋의 자리.
    private const string AssetPath = "Assets/07_Data/AttendanceRewardTable.asset";

    [Test]
    public void 보상_표의_1일차와_3일차와_7일차는_골드_100과_젬_5와_젬_100이다()
    {
        // 준비: 실제 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(AssetPath);
        Assert.That(table, Is.Not.Null, $"{AssetPath}를 찾지 못했습니다.");

        // 실행과 확인: 확정 스펙 3장의 값과 같아야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 일곱_칸이_모두_바른_표는_검사를_통과한다()
    {
        // 준비: 칸이 일곱이고 값이 모두 바른 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7);

        // 실행: 검사한다.
        IReadOnlyList<string> problems = AttendanceRewardTableSO.Validate(table);

        // 확인: 틀린 점이 하나도 없어야 한다.
        Assert.That(problems, Is.Empty);
    }

    [Test]
    public void 항목_수가_일곱이_아니면_검사에_걸린다()
    {
        // 준비: 여섯 개짜리 표와 여덟 개짜리 표를 만든다.
        AttendanceRewardTableSO six = CreateTable(6);
        AttendanceRewardTableSO eight = CreateTable(8);

        // 실행과 확인: 둘 다 항목 수 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.Validate(six), Has.Some.Contains("항목 수"));
        Assert.That(AttendanceRewardTableSO.Validate(eight), Has.Some.Contains("항목 수"));
    }

    [Test]
    public void 수량이_0_이하인_항목이_있으면_검사에_걸린다()
    {
        // 준비: 3일차의 수량만 0으로 바꾼 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7, brokenDay: 3, amount: 0, currencyType: CurrencyType.Gem);

        // 실행과 확인: 수량 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.Validate(table), Has.Some.Contains("수량"));
    }

    [Test]
    public void 종류가_골드나_젬이_아닌_항목이_있으면_검사에_걸린다()
    {
        // 준비: 2일차의 종류만 Count로 바꾼 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7, brokenDay: 2, amount: 100, currencyType: CurrencyType.Count);

        // 실행과 확인: 종류 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.Validate(table), Has.Some.Contains("종류"));
    }

    [Test]
    public void 표가_연결되지_않으면_검사에_걸린다()
    {
        // 실행과 확인: 연결되지 않은 표는 검사에서 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.Validate(null), Has.Some.Contains("연결"));
    }

    [Test]
    public void 표에_없는_칸을_물으면_예외가_난다()
    {
        // 준비: 칸이 일곱인 바른 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7);

        // 실행과 확인: 1~7 밖의 칸은 물어볼 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));
    }

    private static AttendanceRewardTableSO CreateTable(
        int count,
        int brokenDay = 0,
        double amount = 0,
        CurrencyType currencyType = CurrencyType.Gold)
    {
        // 기획 값은 Inspector로만 넣으므로, 테스트에서는 같은 모양의 JSON으로 만든다.
        string rewards = string.Empty;
        for (int day = 1; day <= count; day++)
        {
            bool isBroken = day == brokenDay;
            int type = (int)(isBroken ? currencyType : CurrencyType.Gold);
            double value = isBroken ? amount : 100;
            rewards += $"{{\"_type\":{type},\"_amount\":{value}}}";
            if (day < count)
            {
                rewards += ",";
            }
        }

        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite($"{{\"_rewards\":[{rewards}]}}", table);
        return table;
    }
}
