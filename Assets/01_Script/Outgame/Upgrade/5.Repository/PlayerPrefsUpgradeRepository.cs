using System.Globalization;
using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 글자로 저장하는 저장소.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    public int LoadLevel(UpgradeType type)
    {
        // 저장된 글자를 읽는다. 없으면 빈 글자다.
        string raw = PlayerPrefs.GetString(GetKey(type), string.Empty);

        // 기기 언어와 상관없이 정수로 읽고, 읽지 못하거나 음수면 0을 돌려준다.
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int level) || level < 0)
        {
            return 0;
        }

        return level;
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 기기 언어와 상관없이 같은 글자로 바꿔 적는다.
        PlayerPrefs.SetString(GetKey(type), level.ToString(CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    private static string GetKey(UpgradeType type)
    {
        // 업그레이드 종류마다 키를 따로 둔다.
        return $"Upgrade_{type}";
    }
}
