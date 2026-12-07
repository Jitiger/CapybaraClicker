using System;

// 재화의 종류와 금액을 함께 들고, 재화가 지켜야 할 규칙을 지키는 값 객체.
public readonly struct Currency : IEquatable<Currency>, IComparable<Currency>
{
    public CurrencyType Type { get; }
    public double Amount { get; }

    public bool IsZero => Amount == 0;

    public Currency(CurrencyType type, double amount)
    {
        // 정의되지 않은 종류와 Count는 재화가 아니다.
        if (type < 0 || type >= CurrencyType.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "정의되지 않은 재화 종류입니다.");
        }

        // NaN과 무한대는 금액이 아니다.
        if (double.IsNaN(amount) || double.IsInfinity(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 유한한 숫자여야 합니다.");
        }

        // 음수 금액은 처음부터 있으면 안 된다.
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 0 이상이어야 합니다.");
        }

        // -0을 0으로 맞춰 같은 값으로 본다.
        Type = type;
        Amount = amount == 0 ? 0 : amount;
    }

    public static Currency operator +(Currency left, Currency right)
    {
        // 같은 종류끼리만 더한다.
        EnsureSameType(left, right);
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        // 같은 종류끼리만 빼고, 음수가 되면 0에서 멈춘다.
        EnsureSameType(left, right);
        return new Currency(left.Type, Math.Max(0, left.Amount - right.Amount));
    }

    public static Currency operator *(Currency currency, double multiplier)
    {
        // 배율은 숫자를 곱해서 적용한다.
        return new Currency(currency.Type, currency.Amount * multiplier);
    }

    public static Currency operator *(double multiplier, Currency currency)
    {
        // 숫자를 앞에 써도 같은 결과를 낸다.
        return currency * multiplier;
    }

    public static bool operator ==(Currency left, Currency right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(Currency left, Currency right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Currency left, Currency right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        return left.CompareTo(right) >= 0;
    }

    public int CompareTo(Currency other)
    {
        // 같은 종류끼리만 크기를 견준다.
        EnsureSameType(this, other);
        return Amount.CompareTo(other.Amount);
    }

    public bool Equals(Currency other)
    {
        // 종류와 금액이 모두 같아야 같은 값이다.
        return Type == other.Type && Amount.Equals(other.Amount);
    }

    public override bool Equals(object obj)
    {
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Amount);
    }

    public string ToFormattedString()
    {
        // 화면에 적는 모양은 ToFormattedString 하나로 정한다.
        return Amount.ToFormattedString();
    }

    public override string ToString()
    {
        return ToFormattedString();
    }

    private static void EnsureSameType(Currency left, Currency right)
    {
        // 종류가 다르면 계산하지 않고 예외를 던진다.
        if (left.Type != right.Type)
        {
            throw new InvalidOperationException($"다른 종류의 재화끼리는 계산할 수 없습니다. ({left.Type}, {right.Type})");
        }
    }
}
