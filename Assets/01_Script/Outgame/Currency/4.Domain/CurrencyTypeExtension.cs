// 재화 종류를 화면에 적는 이름으로 바꾸는 확장 메서드 모음.
// 화면에 보이는 재화 이름은 모두 여기에서만 정한다.
public static class CurrencyTypeExtension
{
    // 한글 글자가 시작하는 코드와 한 글자가 가지는 받침의 가짓수.
    private const int HangulFirst = 0xAC00;
    private const int FinalConsonantCount = 28;

    public static string ToDisplayName(this CurrencyType type)
    {
        // 종류마다 화면에 적을 이름을 고른다.
        switch (type)
        {
            case CurrencyType.Gold: return "골드";
            case CurrencyType.Gem: return "젬";
            default: return type.ToString();
        }
    }

    // 「젬을」, 「골드를」처럼 목적어 조사를 붙인 이름.
    public static string ToObjectPhrase(this CurrencyType type)
    {
        string name = ToDisplayName(type);
        return name + (HasFinalConsonant(name) ? "을" : "를");
    }

    private static bool HasFinalConsonant(string word)
    {
        // 빈 글자에는 조사를 고를 근거가 없으므로 받침이 없는 것으로 본다.
        if (string.IsNullOrEmpty(word))
        {
            return false;
        }

        // 마지막 글자가 한글이 아니면 받침을 셀 수 없다.
        char last = word[word.Length - 1];
        if (last < HangulFirst || last > 0xD7A3)
        {
            return false;
        }

        // 한글 한 글자는 받침 28가지를 돌아가며 쓰므로, 나머지가 0이면 받침이 없다.
        return (last - HangulFirst) % FinalConsonantCount != 0;
    }
}
