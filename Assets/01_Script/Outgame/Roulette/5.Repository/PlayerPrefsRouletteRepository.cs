using System;
using System.Globalization;
using UnityEngine;

// 룰렛 상태를 계정(이메일)마다 PlayerPrefs에 저장하는 저장소.
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    // 날짜는 기기 언어와 상관없이 같은 글자로 적는다.
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙이는 로그인한 계정의 이메일.
    private readonly string _email;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 비어 있으면 계정의 칸을 고를 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소에는 로그인한 계정의 이메일이 필요합니다.", nameof(email));
        }

        _email = email;
    }

    public Roulette Load()
    {
        // 두 키가 모두 없으면 한 번도 저장한 적이 없는 첫 실행이다. 깨진 것이 아니므로 경고하지 않는다.
        bool hasCount = PlayerPrefs.HasKey(CountKey);
        bool hasDate = PlayerPrefs.HasKey(DateKey);
        if (!hasCount && !hasDate)
        {
            return new Roulette();
        }

        // 돌린 횟수를 읽는다. 키가 없으면 음수가 되어 깨짐으로 걸린다.
        int usedCount = PlayerPrefs.GetInt(CountKey, -1);

        // 날짜를 읽는다. 빈 글자는 "돌린 날 없음"이고, 읽지 못하는 글자는 깨진 것이다.
        string rawDate = PlayerPrefs.GetString(DateKey, string.Empty);
        DateTime? lastSpinDate = null;
        bool isDateBroken = false;
        if (!string.IsNullOrEmpty(rawDate))
        {
            if (DateTime.TryParseExact(rawDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                lastSpinDate = parsed.Date;
            }
            else
            {
                isDateBroken = true;
            }
        }

        // 횟수가 음수이거나, 날짜를 읽지 못했거나, "0회 ⇔ 날짜 없음"을 어겼으면 깨진 것이다.
        // 횟수가 하루 횟수보다 커도 깨진 것으로 보지 않는다. 하루 횟수를 줄인 뒤일 수 있다(확정 스펙 4장).
        bool isBroken = isDateBroken
            || usedCount < 0
            || (usedCount == 0) != (lastSpinDate == null);

        // 깨졌으면 둘 다 기본값으로 돌려 어긋난 상태를 만들지 않고, 경고만 한 줄 남긴다.
        if (isBroken)
        {
            Debug.LogWarning($"{_email}의 룰렛 저장값이 깨져 처음 상태로 되돌립니다. (횟수: {usedCount}, 날짜: \"{rawDate}\")");
            return new Roulette();
        }

        return new Roulette(usedCount, lastSpinDate);
    }

    public void Save(IReadOnlyRoulette roulette)
    {
        // 저장할 룰렛이 없으면 적을 것도 없다.
        if (roulette == null)
        {
            throw new ArgumentNullException(nameof(roulette));
        }

        // 두 값을 함께 적는다. 돌린 날이 없으면 빈 글자로 둔다.
        PlayerPrefs.SetInt(CountKey, roulette.UsedCount);
        PlayerPrefs.SetString(
            DateKey,
            roulette.LastSpinDate?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty);

        // 돌리기는 자주 일어나지 않으므로 바로 디스크에 기록한다.
        PlayerPrefs.Save();
    }

    // 계정의 이메일 뒤에 돌린 횟수를 둔다. 예: capy@clicker.dev_Roulette_UsedCount
    private string CountKey => $"{_email}_Roulette_UsedCount";

    // 계정의 이메일 뒤에 마지막으로 돌린 날짜를 둔다. 예: capy@clicker.dev_Roulette_LastSpinDate
    private string DateKey => $"{_email}_Roulette_LastSpinDate";
}
