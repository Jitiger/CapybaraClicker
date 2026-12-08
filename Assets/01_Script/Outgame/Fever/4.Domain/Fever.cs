using System;

// 피버의 규칙을 가진 엔티티. 손 클릭을 모아 피버를 켜고, 흘러간 시간만큼 남은 시간을 줄인다.
// Unity를 모르므로 시간은 Tick의 인자로 받는다(ADR-4).
public class Fever : IReadOnlyFever
{
    // 피버 중 게이지에 적는 글.
    private const string ActivePercentText = "MAX!";

    private readonly FeverSpec _spec;

    public Fever(FeverSpec spec)
    {
        // 기획 값이 없으면 규칙을 정할 수 없다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "피버 기획 값이 없습니다.");
        }

        // 필요한 클릭 수는 1 이상이어야 한다.
        if (spec.RequiredClicks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.RequiredClicks, "필요한 클릭 수는 0보다 커야 합니다.");
        }

        // 지속 시간은 0보다 큰 유한한 값이어야 한다.
        if (!(spec.DurationSeconds > 0f) || float.IsInfinity(spec.DurationSeconds))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DurationSeconds, "지속 시간은 0보다 큰 유한한 값이어야 합니다.");
        }

        // 대미지 배수는 1보다 큰 유한한 값이어야 한다.
        if (!(spec.DamageMultiplier > 1f) || float.IsInfinity(spec.DamageMultiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(spec), spec.DamageMultiplier, "대미지 배수는 1보다 큰 유한한 값이어야 합니다.");
        }

        _spec = spec;
    }

    public int ChargedCount { get; private set; }

    public bool IsActive { get; private set; }

    public float RemainingSeconds { get; private set; }

    public float DamageMultiplier => IsActive ? _spec.DamageMultiplier : 1f;

    public float GaugeRatio => IsActive
        ? RemainingSeconds / _spec.DurationSeconds
        : (float)ChargedCount / _spec.RequiredClicks;

    public string PercentText => IsActive
        ? ActivePercentText
        : ChargedCount * 100 / _spec.RequiredClicks + "%";

    public bool TryCharge()
    {
        // 피버 중에는 더 모으지 않는다(R6).
        if (IsActive)
        {
            return false;
        }

        // 손 클릭 한 번을 모은다.
        ChargedCount++;

        // 필요한 수에 닿으면 그 자리에서 피버를 켠다(R3).
        if (ChargedCount >= _spec.RequiredClicks)
        {
            IsActive = true;
            RemainingSeconds = _spec.DurationSeconds;
        }

        return true;
    }

    public bool Tick(float seconds)
    {
        // 피버 중이 아니거나 흘린 시간이 0 이하(또는 NaN)면 아무것도 바뀌지 않는다.
        if (!IsActive || !(seconds > 0f))
        {
            return false;
        }

        // 남은 시간을 흘린 만큼 줄인다.
        RemainingSeconds -= seconds;

        // 아직 남았으면 피버를 이어 간다.
        if (RemainingSeconds > 0f)
        {
            return true;
        }

        // 시간이 다 되면 피버를 끝내고 게이지를 비운다(R8).
        IsActive = false;
        RemainingSeconds = 0f;
        ChargedCount = 0;
        return true;
    }
}
