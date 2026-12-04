using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 글자로 저장하는 저장소.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    public double Load(CurrencyType type)
    {
        // 저장된 글자를 읽는다. 없으면 빈 글자다.
        string raw = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 기기 언어와 상관없이 숫자로 읽고, 읽지 못하면 0을 돌려준다.
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double balance))
        {
            return 0;
        }

        return balance;
    }

    public void Save(CurrencyType type, double balance)
    {
        // 기기 언어와 상관없이 같은 글자로 바꿔 적는다.
        PlayerPrefs.SetString(GetKey(type), balance.ToString("R", CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    private static string GetKey(CurrencyType type)
    {
        // 재화 종류마다 키를 따로 둔다.
        return $"currency.{type}";
    }
}
