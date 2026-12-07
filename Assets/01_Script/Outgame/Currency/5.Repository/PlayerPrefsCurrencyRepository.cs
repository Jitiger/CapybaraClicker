using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 계정마다 글자로 저장하는 저장소.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    // 모든 키 앞에 붙이는 로그인한 계정의 이메일.
    private readonly string _email;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 비어 있으면 계정의 칸을 고를 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new System.ArgumentException("저장소에는 로그인한 계정의 이메일이 필요합니다.", nameof(email));
        }

        _email = email;
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 글자를 읽는다. 없으면 빈 글자다.
        string raw = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 기기 언어와 상관없이 숫자로 읽고, 읽지 못하면 0을 돌려준다.
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount))
        {
            return new Currency(type, 0);
        }

        // 음수·NaN·무한대처럼 재화로 만들 수 없는 값이면 0을 돌려준다.
        if (amount < 0 || double.IsNaN(amount) || double.IsInfinity(amount))
        {
            return new Currency(type, 0);
        }

        return new Currency(type, amount);
    }

    public void Save(Currency currency)
    {
        // 기기 언어와 상관없이 같은 글자로 바꿔 적는다.
        PlayerPrefs.SetString(GetKey(currency.Type), currency.Amount.ToString("R", CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    private string GetKey(CurrencyType type)
    {
        // 계정의 이메일 뒤에 재화 종류마다 키를 따로 둔다. 예: capy@clicker.dev_Currency_Gold
        return $"{_email}_Currency_{type}";
    }
}
