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
        // 준비: 1~7일차가 한 번씩 있고 값이 모두 바른 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7);

        // 실행: 검사한다.
        bool result = AttendanceRewardTableSO.TryValidate(table, out string message);

        // 확인: 통과하고 알릴 말이 없어야 한다.
        Assert.That(result, Is.True, message);
        Assert.That(message, Is.Empty);
    }

    [Test]
    public void 항목_수가_일곱이_아니면_검사에_걸린다()
    {
        // 준비: 여섯 개짜리 표와 여덟 개짜리 표를 만든다.
        AttendanceRewardTableSO six = CreateTable(6);
        AttendanceRewardTableSO eight = CreateTable(8);

        // 실행과 확인: 둘 다 항목 수 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.TryValidate(six, out string sixMessage), Is.False);
        Assert.That(sixMessage, Does.Contain("항목 수"));
        Assert.That(AttendanceRewardTableSO.TryValidate(eight, out _), Is.False);
    }

    [Test]
    public void 수량이_0_이하인_항목이_있으면_검사에_걸린다()
    {
        // 준비: 3일차의 수량만 0으로 바꾼 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7, brokenDay: 3, amount: 0, currencyType: CurrencyType.Gem);

        // 실행과 확인: 수량 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.TryValidate(table, out string message), Is.False);
        Assert.That(message, Does.Contain("수량"));
    }

    [Test]
    public void 종류가_골드나_젬이_아닌_항목이_있으면_검사에_걸린다()
    {
        // 준비: 2일차의 종류만 Count로 바꾼 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(7, brokenDay: 2, amount: 100, currencyType: CurrencyType.Count);

        // 실행과 확인: 종류 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.TryValidate(table, out string message), Is.False);
        Assert.That(message, Does.Contain("종류"));
    }

    [Test]
    public void 표가_연결되지_않으면_검사에_걸린다()
    {
        // 실행과 확인: 연결되지 않은 표는 검사에서 걸려야 한다.
        Assert.That(AttendanceRewardTableSO.TryValidate(null, out string message), Is.False);
        Assert.That(message, Does.Contain("연결"));
    }

    private static AttendanceRewardTableSO CreateTable(
        int count,
        int brokenDay = 0,
        double amount = 0,
        CurrencyType currencyType = CurrencyType.Gold)
    {
        // 기획 값은 Inspector로만 넣으므로, 테스트에서는 같은 모양의 JSON으로 만든다.
        string specs = string.Empty;
        for (int day = 1; day <= count; day++)
        {
            bool isBroken = day == brokenDay;
            int type = (int)(isBroken ? currencyType : CurrencyType.Gold);
            double value = isBroken ? amount : 100;
            specs += $"{{\"_day\":{day},\"_currencyType\":{type},\"_amount\":{value}}}";
            if (day < count)
            {
                specs += ",";
            }
        }

        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite($"{{\"_specs\":[{specs}]}}", table);
        return table;
    }
}
