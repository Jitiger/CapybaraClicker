using UnityEngine;

// 골드와 클릭 파워, 자동 파워 같은 게임 데이터를 관리하는 싱글톤 클래스.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1;
    [SerializeField] private double _autoPower = 1;

    private double _gold;

    public double Gold => _gold;
    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public void AddGold(double amount)
    {
        // 0 이하면 아무것도 하지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 골드를 더한다.
        _gold += amount;

        // 현재 골드를 Console에 출력한다.
        Debug.Log($"골드: {_gold}");
    }
}
