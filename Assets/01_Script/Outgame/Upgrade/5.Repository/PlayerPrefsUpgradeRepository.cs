using System.Globalization;
using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 계정마다 글자로 저장하는 저장소.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    // 모든 키 앞에 붙이는 로그인한 계정의 이메일.
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 비어 있으면 계정의 칸을 고를 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new System.ArgumentException("저장소에는 로그인한 계정의 이메일이 필요합니다.", nameof(email));
        }

        _email = email;
    }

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

    private string GetKey(UpgradeType type)
    {
        // 계정의 이메일 뒤에 업그레이드 종류마다 키를 따로 둔다. 예: capy@clicker.dev_Upgrade_ClickFlat
        return $"{_email}_Upgrade_{type}";
    }
}
