// 피버 상태를 읽기만 하는 약속. 화면과 인게임은 이 약속으로만 엔티티를 본다.
public interface IReadOnlyFever
{
    // 모은 손 클릭 수. 0부터 가득 찰 때까지다.
    int ChargedCount { get; }

    // 지금 피버 중인가.
    bool IsActive { get; }

    // 피버가 끝나기까지 남은 시간(초). 피버 중이 아니면 0이다.
    float RemainingSeconds { get; }

    // 대미지와 골드에 곱할 배수. 피버 중이 아니면 1이다.
    double DamageMultiplier { get; }

    // 게이지에 그릴 비율(0~1). 피버 중에는 남은 시간의 비율이다.
    float GaugeRatio { get; }

    // 게이지에 적을 글. 피버 중에는 MAX!다.
    string PercentText { get; }
}
