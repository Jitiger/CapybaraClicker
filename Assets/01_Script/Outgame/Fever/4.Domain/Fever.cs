using System;

// 피버의 규칙을 가진 엔티티. 손 클릭을 모아 피버를 켜고, 흐른 시간만큼 줄이다 끝낸다.
// 기획 값이 규칙을 어겼는지는 생성자가 검사한다(ADR-6). Unity와 시계를 모른다.
public class Fever : IReadOnlyFever
{
    // 피버 중 게이지에 적는 글.
    private const string MaxText = "MAX!";

    private readonly FeverSpec _spec;

    public int ChargedCount { get; private set; }
    public bool IsActive { get; private set; }
    public float RemainingSeconds { get; private set; }

    public Fever(FeverSpec spec)
    {
        // 기획 값이 없으면 규칙을 세울 수 없다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        // 한 번도 누르지 않고 찰 수는 없다.
        if (spec.RequiredClicks < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.RequiredClicks, "필요한 클릭 수는 1 이상이어야 합니다.");
        }

        // 지속 시간은 0보다 큰 유한한 수여야 한다.
        if (spec.DurationSeconds <= 0 || float.IsNaN(spec.DurationSeconds) || float.IsInfinity(spec.DurationSeconds))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DurationSeconds, "지속 시간은 0보다 큰 유한한 수여야 합니다.");
        }

        // 배수가 1 이하면 피버가 아니다.
        if (spec.DamageMultiplier <= 1 || double.IsNaN(spec.DamageMultiplier) || double.IsInfinity(spec.DamageMultiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DamageMultiplier, "대미지 배수는 1보다 큰 유한한 수여야 합니다.");
        }

        _spec = spec;
    }

    // 피버 중에만 배수가 걸린다. 게이지를 가득 채우는 클릭은 아직 피버가 아니라 평소 대미지다(R4).
    public double DamageMultiplier => IsActive ? _spec.DamageMultiplier : 1d;

    // 피버 중에는 남은 시간의 비율을, 모으는 중에는 모은 비율을 그린다(R7).
    public float GaugeRatio => IsActive
        ? RemainingSeconds / _spec.DurationSeconds
        : (float)ChargedCount / _spec.RequiredClicks;

    // 피버 중에는 MAX!, 모으는 중에는 비율을 내림해 적는다.
    public string PercentText => IsActive ? MaxText : $"{(int)Math.Floor(GaugeRatio * 100)}%";

    public bool TryCharge()
    {
        // 피버 중에는 눌러도 더 차지 않는다(R6).
        if (IsActive)
        {
            return false;
        }

        // 손 클릭 한 번이 한 칸이다(R1).
        ChargedCount++;

        // 다 모으면 그 자리에서 피버가 시작된다(R3).
        if (ChargedCount >= _spec.RequiredClicks)
        {
            IsActive = true;
            RemainingSeconds = _spec.DurationSeconds;
        }

        return true;
    }

    public bool Tick(float seconds)
    {
        // 피버 중이 아니거나 흐른 시간이 없으면 아무것도 바뀌지 않는다.
        if (!IsActive || seconds <= 0)
        {
            return false;
        }

        // 흐른 만큼 남은 시간을 줄인다.
        RemainingSeconds -= seconds;

        // 시간이 다 되면 피버가 끝나고 게이지는 0부터 다시 모은다(R8).
        if (RemainingSeconds <= 0)
        {
            IsActive = false;
            RemainingSeconds = 0f;
            ChargedCount = 0;
        }

        return true;
    }
}
