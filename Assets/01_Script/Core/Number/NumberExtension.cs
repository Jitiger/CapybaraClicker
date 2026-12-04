// 큰 숫자를 1.2K, 3.4M처럼 짧게 바꾸는 확장 메서드 모음.
public static class NumberExtension
{
    private static readonly string[] Units = { "", "K", "M", "B", "T" };

    public static string ToFormattedString(this double value)
    {
        // 1000 미만은 정수로 그대로 보여 준다.
        if (value < 1000)
        {
            return value.ToString("0");
        }

        // 1000으로 나눌 수 있는 만큼 나누고 단위를 올린다.
        int unitIndex = 0;
        while (value >= 1000 && unitIndex < Units.Length - 1)
        {
            value /= 1000;
            unitIndex++;
        }

        // 소수 둘째 자리까지 단위와 함께 보여 준다.
        return value.ToString("0.##") + Units[unitIndex];
    }
}
