using UnityEngine;

// 한 번 때린 정보를 묶어 피드백에 넘기는 구조체.
public readonly struct ClickInfo
{
    public readonly double Damage;
    public readonly Vector2 HitPosition;
    public readonly ClickType ClickType;

    public ClickInfo(double damage, Vector2 hitPosition, ClickType clickType)
    {
        Damage = damage;
        HitPosition = hitPosition;
        ClickType = clickType;
    }

    // 위치만 바꾼 새 ClickInfo를 만든다.
    public ClickInfo WithHitPosition(Vector2 hitPosition)
    {
        return new ClickInfo(Damage, hitPosition, ClickType);
    }
}
