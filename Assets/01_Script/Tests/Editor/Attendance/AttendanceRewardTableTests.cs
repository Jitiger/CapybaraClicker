using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

// 서버 CSV에서 읽은 출석 보상 표의 값과 검사 규칙을 확인하는 테스트.
public class AttendanceRewardTableTests
{
    // 서버가 꺼졌을 때 대신 쓰는 기획 에셋의 자리.
    private const string FallbackAssetPath = "Assets/07_Data/AttendanceRewardTable.asset";

    // 게임 서버의 tables/attendance_rewards.csv와 같은 내용.
    private const string ServerCsv =
        "day,type,amount\n" +
        "1,Gold,100\n" +
        "2,Gold,100\n" +
        "3,Gem,5\n" +
        "4,Gold,100\n" +
        "5,Gold,100\n" +
        "6,Gem,5\n" +
        "7,Gem,100\n";

    [Test]
    public void 서버_CSV로_읽은_표의_1일차와_3일차와_7일차는_골드_100과_젬_5와_젬_100이다()
    {
        // 준비: 서버가 주는 것과 같은 CSV를 읽는다.
        AttendanceRewardTable table = ServerAttendanceRewardSource.Parse(ServerCsv);

        // 실행과 확인: 확정 스펙 3장의 값과 같아야 한다.
        Assert.That(table.GetReward(1), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
        Assert.That(table.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 서버_CSV로_읽은_표는_검사를_통과한다()
    {
        // 준비: 서버가 주는 것과 같은 CSV를 읽는다.
        AttendanceRewardTable table = ServerAttendanceRewardSource.Parse(ServerCsv);

        // 실행과 확인: 틀린 점이 하나도 없어야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Is.Empty);
    }

    [Test]
    public void CSV의_줄_순서가_뒤섞여_있어도_일차_순으로_담는다()
    {
        // 준비: 7일차가 먼저, 1일차가 나중에 적힌 CSV를 만든다.
        string shuffled = "day,type,amount\n7,Gem,100\n1,Gold,100\n";

        // 실행: 읽는다.
        AttendanceRewardTable table = ServerAttendanceRewardSource.Parse(shuffled);

        // 확인: 자리가 곧 칸 번호이므로 1일차가 앞에 와야 한다.
        Assert.That(table.Rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.Rewards[1].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void CSV의_칸을_자리가_아니라_머리글_이름으로_찾는다()
    {
        // 준비: 칸 순서를 바꾸고 머리글의 대소문자도 바꾼 CSV를 만든다.
        string reordered = "Amount,TYPE,day\n100,Gold,1\n5,Gem,2\n";

        // 실행: 읽는다.
        AttendanceRewardTable table = ServerAttendanceRewardSource.Parse(reordered);

        // 확인: 자리가 달라도 이름으로 찾았으므로 값이 바르게 들어가야 한다.
        Assert.That(table.Rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(table.Rewards[1].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 5)));
    }

    [Test]
    public void 항목_수가_일곱이_아니면_검사에_걸린다()
    {
        // 준비: 여섯 칸짜리 표와 여덟 칸짜리 표를 만든다.
        AttendanceRewardTable six = CreateTable(6);
        AttendanceRewardTable eight = CreateTable(8);

        // 실행과 확인: 둘 다 항목 수 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTable.Validate(six), Has.Some.Contains("항목 수"));
        Assert.That(AttendanceRewardTable.Validate(eight), Has.Some.Contains("항목 수"));
    }

    [Test]
    public void 수량이_0_이하인_항목이_있으면_검사에_걸린다()
    {
        // 준비: 3일차의 수량만 0으로 바꾼 표를 만든다.
        AttendanceRewardTable table = CreateTable(7, brokenDay: 3, amount: 0, currencyType: CurrencyType.Gem);

        // 실행과 확인: 수량 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contains("수량"));
    }

    [Test]
    public void 종류가_골드나_젬이_아닌_항목이_있으면_검사에_걸린다()
    {
        // 준비: 2일차의 종류만 Count로 바꾼 표를 만든다.
        AttendanceRewardTable table = CreateTable(7, brokenDay: 2, amount: 100, currencyType: CurrencyType.Count);

        // 실행과 확인: 종류 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contains("종류"));
    }

    [Test]
    public void 서버가_모르는_종류를_보내면_검사에_걸린다()
    {
        // 준비: 종류가 Gold도 Gem도 아닌 CSV를 만든다.
        string unknownType = "day,type,amount\n1,Ruby,100\n";

        // 실행: 읽는다. 읽기에서 터지지 않고 표 검사에서 걸려야 한다.
        AttendanceRewardTable table = ServerAttendanceRewardSource.Parse(unknownType);

        // 확인: 종류 때문에 걸려야 한다.
        Assert.That(AttendanceRewardTable.Validate(table), Has.Some.Contains("종류"));
    }

    [Test]
    public void 서버가_꺼졌을_때_쓰는_기획_에셋은_서버_CSV와_같은_값이다()
    {
        // 준비: 대비책으로 쓰는 실제 기획 에셋을 읽는다.
        AttendanceRewardTableSO fallback = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(FallbackAssetPath);
        Assert.That(fallback, Is.Not.Null, $"{FallbackAssetPath}를 찾지 못했습니다.");

        // 실행: 기획 값과 서버 CSV를 각각 표로 바꾼다.
        AttendanceRewardTable fromAsset = fallback.ToTable();
        AttendanceRewardTable fromServer = ServerAttendanceRewardSource.Parse(ServerCsv);

        // 확인: 대비책이 규칙을 지키고, 일곱 칸이 서버와 모두 같아야 한다.
        Assert.That(AttendanceRewardTable.Validate(fromAsset), Is.Empty);
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            Assert.That(fromAsset.GetReward(day), Is.EqualTo(fromServer.GetReward(day)), $"{day}일차가 서버와 다릅니다.");
        }
    }

    [Test]
    public void 표를_받지_못했으면_검사에_걸린다()
    {
        // 실행과 확인: 받지 못한 표는 검사에서 걸려야 한다.
        Assert.That(AttendanceRewardTable.Validate(null), Has.Some.Contains("받지 못했습니다"));
    }

    [Test]
    public void 표에_없는_칸을_물으면_예외가_난다()
    {
        // 준비: 칸이 일곱인 바른 표를 만든다.
        AttendanceRewardTable table = CreateTable(7);

        // 실행과 확인: 1~7 밖의 칸은 물어볼 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));
    }

    private static AttendanceRewardTable CreateTable(
        int count,
        int brokenDay = 0,
        double amount = 0,
        CurrencyType currencyType = CurrencyType.Gold)
    {
        // 한 칸만 일부러 틀리게 하고 나머지는 모두 바른 값으로 채운다.
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        for (int day = 1; day <= count; day++)
        {
            bool isBroken = day == brokenDay;
            rewards.Add(isBroken
                ? new AttendanceReward(currencyType, amount)
                : new AttendanceReward(CurrencyType.Gold, 100));
        }

        return new AttendanceRewardTable(rewards);
    }
}
