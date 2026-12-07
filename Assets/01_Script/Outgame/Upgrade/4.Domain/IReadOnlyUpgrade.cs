// 업그레이드를 읽기만 하는 약속. 레벨을 올리는 일은 UpgradeManager만 한다.
public interface IReadOnlyUpgrade
{
    UpgradeType Type { get; }
    UpgradeSpec Spec { get; }
    int Level { get; }
    bool IsMaxLevel { get; }
    Currency Cost { get; }
    double Effect { get; }
}
