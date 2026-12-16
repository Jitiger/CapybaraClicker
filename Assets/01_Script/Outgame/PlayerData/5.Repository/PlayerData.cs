using System.Collections.Generic;

// 한 플레이어의 진행 데이터를 서버와 한 번에 주고받기 위해 한 덩어리로 묶은 클래스.
// Newtonsoft.Json이 필드 이름을 그대로 JSON 키로 쓰므로, 서버와 맞춘 이름의 public 필드로 둔다.
public class PlayerData
{
    // 재화 종류를 키로 잔액을 담는다. 예: {"Gold": 1500.5, "Gem": 15}
    public Dictionary<CurrencyType, double> currencies = new Dictionary<CurrencyType, double>();

    // 업그레이드 종류를 키로 레벨을 담는다. 예: {"ClickFlat": 3}
    public Dictionary<UpgradeType, int> upgrades = new Dictionary<UpgradeType, int>();
}
